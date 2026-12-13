using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

[Authorize(Roles = "Ouvinte")]
public class PerfilController : Controller
{
    private const string PastaFotos = "/uploads/perfis/";
    private const long TamanhoMaximo = 2 * 1024 * 1024; // 2 MB
    private static readonly string[] ExtensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly IWebHostEnvironment _env;

    public PerfilController(AppDbContext context, IPasswordHasher<Usuario> hasher, IWebHostEnvironment env)
    {
        _context = context;
        _hasher = hasher;
        _env = env;
    }

    private int ObterIdUsuario()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    // ---------------------------------------------------------------
    // GET: /Perfil
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int idUsuario = ObterIdUsuario();

        var usuario = await _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario)
            .Select(u => new { u.Nome, u.Email, u.CaminhoFoto, u.Tipo })
            .FirstOrDefaultAsync();

        if (usuario == null)
            return RedirectToAction("Index", "LoginCadastro");

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdUsuario == idUsuario)
            .OrderByDescending(p => p.DataCriacaoPlaylist)
            .Take(3)
            .Select(p => new PerfilPlaylistViewModel
            {
                IdPlaylist = p.IdPlaylist,
                Nome = p.NomePlaylist,
                QtdMusicas = p.IdMusica.Count
            })
            .ToListAsync();

        int qtdPlaylists = await _context.Playlist
            .CountAsync(p => p.IdUsuario == idUsuario);

        int qtdFavoritas = await _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario)
            .SelectMany(u => u.IdMusica)
            .CountAsync();

        var model = new PerfilViewModel
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            CaminhoFoto = usuario.CaminhoFoto,
            TipoDescricao = usuario.Tipo == "A" ? "ADMINISTRADOR" : "OUVINTE",
            QtdPlaylists = qtdPlaylists,
            QtdFavoritas = qtdFavoritas,
            Playlists = playlists
        };

        return View(model);
    }

    // ---------------------------------------------------------------
    // GET: /Perfil/Editar
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Editar()
    {
        int idUsuario = ObterIdUsuario();

        var usuario = await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return RedirectToAction("Index", "LoginCadastro");

        return View(new EditarPerfilViewModel
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            CaminhoFoto = usuario.CaminhoFoto
        });
    }

    // ---------------------------------------------------------------
    // POST: /Perfil/Editar
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarPerfilViewModel model)
    {
        int idUsuario = ObterIdUsuario();

        var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        if (usuario == null)
            return RedirectToAction("Index", "LoginCadastro");

        // a foto atual não vem no formulário: pega do banco para a tela não perdê-la se der erro
        model.CaminhoFoto = usuario.CaminhoFoto;

        var nome = (model.Nome ?? "").Trim();
        var email = (model.Email ?? "").Trim().ToLowerInvariant();

        // e-mail não pode ser de outra pessoa
        if (email.Length > 0 &&
            await _context.Usuario.AnyAsync(u => u.Email == email && u.IdUsuario != idUsuario))
        {
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está em uso.");
        }

        // troca de senha: só se preencheu alguma coisa
        bool trocarSenha = !string.IsNullOrEmpty(model.SenhaAtual) || !string.IsNullOrEmpty(model.NovaSenha);

        if (trocarSenha)
        {
            if (string.IsNullOrEmpty(model.SenhaAtual))
                ModelState.AddModelError(nameof(model.SenhaAtual), "Informe a senha atual.");
            else if (_hasher.VerifyHashedPassword(usuario, usuario.Senha, model.SenhaAtual) == PasswordVerificationResult.Failed)
                ModelState.AddModelError(nameof(model.SenhaAtual), "Senha atual incorreta.");

            if (string.IsNullOrEmpty(model.NovaSenha))
                ModelState.AddModelError(nameof(model.NovaSenha), "Informe a nova senha.");
        }

        // foto: extensão e tamanho
        string? extensao = null;
        if (model.Foto != null && model.Foto.Length > 0)
        {
            extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();

            if (!ExtensoesPermitidas.Contains(extensao))
                ModelState.AddModelError(nameof(model.Foto), "Use uma imagem JPG, PNG ou WEBP.");
            else if (model.Foto.Length > TamanhoMaximo)
                ModelState.AddModelError(nameof(model.Foto), "A foto deve ter no máximo 2 MB.");
        }

        if (!ModelState.IsValid)
            return View(model);

        string? fotoAntiga = usuario.CaminhoFoto;
        bool fotoMudou = false;

        if (extensao != null)
        {
            // salva o arquivo em wwwroot/uploads/perfis com nome único
            var pasta = Path.Combine(_env.WebRootPath, "uploads", "perfis");
            Directory.CreateDirectory(pasta);

            var nomeArquivo = $"{idUsuario}_{Guid.NewGuid():N}{extensao}";
            await using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
            {
                await model.Foto!.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = PastaFotos + nomeArquivo;
            fotoMudou = true;
        }
        else if (model.RemoverFoto && fotoAntiga != null)
        {
            usuario.CaminhoFoto = null;
            fotoMudou = true;
        }

        usuario.Nome = nome;
        usuario.Email = email;

        if (trocarSenha)
            usuario.Senha = _hasher.HashPassword(usuario, model.NovaSenha!);

        await _context.SaveChangesAsync();

        // só apaga a foto antiga depois que o banco salvou
        if (fotoMudou)
            ApagarArquivoDeFoto(fotoAntiga);

        TempData["Sucesso"] = "Perfil atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private void ApagarArquivoDeFoto(string? caminho)
    {
        // só apaga arquivos criados por este upload, nunca outros do site
        if (string.IsNullOrWhiteSpace(caminho) || !caminho.StartsWith(PastaFotos))
            return;

        var arquivo = Path.Combine(_env.WebRootPath, "uploads", "perfis", Path.GetFileName(caminho));

        try
        {
            if (System.IO.File.Exists(arquivo))
                System.IO.File.Delete(arquivo);
        }
        catch (IOException)
        {
            // arquivo em uso: ignora, não é motivo para falhar o salvamento
        }
    }
}