using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

// Só entra quem está logado; quem não está é mandado para o LoginPath configurado no Program.cs
[Authorize]
public class PerfilController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    // Regras da foto de perfil
    private static readonly string[] ExtensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanhoMaximoFoto = 2 * 1024 * 1024;   // 2 MB
    private const string PastaFotos = "/imgs/usuarios/";       // mesma pasta usada no Bibliotec

    public PerfilController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    // GET /Perfil
    public async Task<IActionResult> Index()
    {
        // O Id do usuário foi gravado no cookie quando ele fez login
        if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var idUsuario))
            return await Deslogar();

        // Dados do usuário (somente leitura, por isso AsNoTracking)
        var usuario = await _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario && !u.ExcluirUsuario)
            .Select(u => new PerfilViewModel
            {
                IdUsuario = u.IdUsuario,
                Nome = u.Nome,
                Email = u.Email,
                Tipo = u.Tipo,
                CaminhoFoto = UrlFoto(u.CaminhoFoto),
                QtdPlaylists = u.Playlist.Count,        // tabela Playlist
                QtdFavoritas = u.IdMusica.Count         // tabela FavoritarMusica
            })
            .FirstOrDefaultAsync();

        // Usuário apagado/inexistente no banco: encerra a sessão
        if (usuario == null)
            return await Deslogar();

        // As 6 playlists mais recentes, com a quantidade de músicas de cada uma
        usuario.Playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdUsuario == idUsuario)
            .OrderByDescending(p => p.DataCriacaoPlaylist)
            .Take(6)
            .Select(p => new PerfilPlaylistItem
            {
                IdPlaylist = p.IdPlaylist,
                Nome = p.NomePlaylist,
                QtdMusicas = p.IdMusica.Count           // tabela PlaylistMusica
            })
            .ToListAsync();

        return View(usuario);
    }

    // ------------------------------------------------------------------
    // EDITAR PERFIL
    // ------------------------------------------------------------------

    // GET /Perfil/Editar : mostra o formulário já preenchido com os dados do banco
    [HttpGet]
    public async Task<IActionResult> Editar()
    {
        var usuario = await BuscarUsuarioLogado(rastrear: false);
        if (usuario == null) return await Deslogar();

        return View(new EditarPerfilViewModel
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            CaminhoFoto = UrlFoto(usuario.CaminhoFoto)
        });
    }

    // POST /Perfil/Editar : valida e salva
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarPerfilViewModel model)
    {
        // Aqui o usuário É rastreado (Tracking), porque vamos alterá-lo e salvar
        var usuario = await BuscarUsuarioLogado(rastrear: true);
        if (usuario == null) return await Deslogar();

        // A foto atual sempre vem do banco (o formulário não é fonte confiável)
        model.CaminhoFoto = UrlFoto(usuario.CaminhoFoto);
        model.Nome = (model.Nome ?? "").Trim();
        model.Email = (model.Email ?? "").Trim();

        // E-mail não pode ser de outra pessoa (a coluna Email é UNIQUE no banco)
        var emailEmUso = await _context.Usuario.AnyAsync(u => u.Email == model.Email && u.IdUsuario != usuario.IdUsuario);
        if (emailEmUso)
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");

        // Troca de senha: só acontece se a pessoa preencher a nova senha
        var querTrocarSenha = !string.IsNullOrWhiteSpace(model.NovaSenha);
        if (querTrocarSenha)
        {
            if (string.IsNullOrWhiteSpace(model.SenhaAtual))
            {
                ModelState.AddModelError(nameof(model.SenhaAtual), "Informe sua senha atual para trocar a senha.");
            }
            else
            {
                var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, model.SenhaAtual);
                if (resultado == PasswordVerificationResult.Failed)
                    ModelState.AddModelError(nameof(model.SenhaAtual), "Senha atual incorreta.");
            }
        }

        // Foto: extensão, tamanho e tipo
        if (model.Foto != null && model.Foto.Length > 0)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();

            if (!ExtensoesPermitidas.Contains(extensao) || !model.Foto.ContentType.StartsWith("image/"))
                ModelState.AddModelError(nameof(model.Foto), "Use uma imagem JPG, PNG ou WEBP.");
            else if (model.Foto.Length > TamanhoMaximoFoto)
                ModelState.AddModelError(nameof(model.Foto), "A foto pode ter no máximo 2 MB.");
        }

        if (!ModelState.IsValid)
            return View(model);

        // ----- Tudo certo: aplica as alterações -----
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;

        if (querTrocarSenha)
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.NovaSenha!);

        var fotoAntiga = usuario.CaminhoFoto;

        if (model.Foto != null && model.Foto.Length > 0)
        {
            // salva a nova foto com nome único (GUID), como no Bibliotec
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
            Directory.CreateDirectory(pasta);

            var nomeArquivo = Guid.NewGuid() + Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
            using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = PastaFotos + nomeArquivo;
        }
        else if (model.RemoverFoto)
        {
            usuario.CaminhoFoto = null;
        }

        await _context.SaveChangesAsync();

        // Se a foto mudou ou foi removida, apaga o arquivo antigo para não acumular lixo
        if (fotoAntiga != usuario.CaminhoFoto)
            ApagarFoto(fotoAntiga);

        // O nome fica guardado no cookie de login: renova o cookie para refletir o novo nome
        await AtualizarCookie(usuario);

        TempData["Sucesso"] = "Perfil atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // ------------------------------------------------------------------
    // Apoio
    // ------------------------------------------------------------------

    /// <summary>Deixa o caminho da foto sempre começando com "/" (o banco pode ter "fotos/x.jpg" sem a barra).</summary>
    private static string? UrlFoto(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho)) return null;
        caminho = caminho.Trim();
        if (caminho.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return caminho;
        return "/" + caminho.TrimStart('~', '/');
    }

    private async Task<Usuario?> BuscarUsuarioLogado(bool rastrear)
    {
        if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var idUsuario))
            return null;

        var consulta = rastrear ? _context.Usuario.AsQueryable() : _context.Usuario.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario && !u.ExcluirUsuario);
    }

    /// <summary>Apaga o arquivo da foto antiga, mas só se ele estiver dentro de wwwroot/imgs/usuarios.</summary>
    private void ApagarFoto(string? caminhoFoto)
    {
        if (string.IsNullOrWhiteSpace(caminhoFoto) || !caminhoFoto.StartsWith(PastaFotos)) return;

        var pasta = Path.GetFullPath(Path.Combine(_environment.WebRootPath, "imgs", "usuarios"));
        var arquivo = Path.GetFullPath(Path.Combine(_environment.WebRootPath, caminhoFoto.TrimStart('/')));

        // segurança: só apaga se o arquivo realmente está dentro da pasta de fotos
        if (arquivo.StartsWith(pasta + Path.DirectorySeparatorChar) && System.IO.File.Exists(arquivo))
            System.IO.File.Delete(arquivo);
    }

    /// <summary>Gera o cookie de novo mantendo as claims atuais, só trocando nome e e-mail.</summary>
    private async Task AtualizarCookie(Usuario usuario)
    {
        var claims = User.Claims
            .Where(c => c.Type != ClaimTypes.Name && c.Type != ClaimTypes.Email)
            .ToList();
        claims.Add(new Claim(ClaimTypes.Name, usuario.Nome));
        claims.Add(new Claim(ClaimTypes.Email, usuario.Email));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    private async Task<IActionResult> Deslogar()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
