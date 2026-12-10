using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class ArtistaController : Controller
{
    private readonly AppDbContext _context;

    public ArtistaController(AppDbContext context)
    {
        _context = context;
    }

    private async Task CarregarPerfilAdminAsync()
    {
        var admin = await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Tipo == "A" && !u.ExcluirUsuario);

        ViewBag.AdminNome = admin?.Nome ?? "Administrador";
        ViewBag.AdminFoto = !string.IsNullOrWhiteSpace(admin?.CaminhoFoto)
            ? admin.CaminhoFoto
            : "/img/Perfil de Rafael.png";
    }

    private async Task CarregarGenerosAsync(NovoArtistaViewModel model)
    {
        var generosBanco = await _context.Genero
            .AsNoTracking()
            .OrderBy(g => g.NomeGenero)
            .Select(g => new SelectListItem
            {
                Value = g.IdGenero.ToString(),
                Text = g.NomeGenero
            })
            .ToListAsync();

        if (generosBanco.Any())
        {
            model.GenerosDisponiveis = generosBanco;
        }
        else
        {
            model.GenerosDisponiveis = new List<SelectListItem>
            {
                new("Pop alternativo", "pop-alternativo"),
                new("Indie brasileiro", "indie-brasileiro"),
                new("R&B e soul", "rnb-soul"),
                new("Eletrônica", "eletronica"),
                new("MPB", "mpb")
            };
        }
    }

    // GET: /Artista -> Redireciona para a listagem de artistas
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Listar));
    }

    // GET: /Artista/Listar
    [HttpGet]
    public async Task<IActionResult> Listar(
        string? busca,
        string? status,
        int pagina = 1)
    {
        int quantidadePorPagina = 20;

        // Foto e nome do administrador (barra superior)
        await CarregarPerfilAdminAsync();

        // Consulta inicial
        var consulta = _context.Artistas
            .Include(a => a.ArtistaMusica)
            .AsQueryable();

        // Pesquisa pelo nome
        if (!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(a =>
                a.NomeArtista.Contains(busca.Trim()));
        }

        // Filtro por status
        if (status == "ativos")
        {
            consulta = consulta.Where(a => !a.InativarArtista);
        }
        else if (status == "inativos")
        {
            consulta = consulta.Where(a => a.InativarArtista);
        }

        // Total de registros encontrados
        int totalArtistas = await consulta.CountAsync();

        // Quantidade de páginas
        int totalPaginas = (int)Math.Ceiling(
            totalArtistas / (double)quantidadePorPagina);

        // Evita páginas inválidas
        if (pagina < 1)
            pagina = 1;

        if (totalPaginas > 0 && pagina > totalPaginas)
            pagina = totalPaginas;

        // Busca os artistas da página atual
        var artistas = await consulta
            .OrderBy(a => a.NomeArtista)
            .Skip((pagina - 1) * quantidadePorPagina)
            .Take(quantidadePorPagina)
            .ToListAsync();

        // Métricas gerais dos cards (não mudam com busca, filtro ou página)
        ViewBag.TotalGeral = await _context.Artistas.CountAsync();
        ViewBag.ArtistasAtivos = await _context.Artistas.CountAsync(a => !a.InativarArtista);
        ViewBag.ArtistasInativos = await _context.Artistas.CountAsync(a => a.InativarArtista);

        // Informações para a View
        ViewBag.Busca = busca;
        ViewBag.Status = status ?? "todos";
        ViewBag.PaginaAtual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalArtistas = totalArtistas;
        ViewBag.QuantidadePorPagina = quantidadePorPagina;

        return View(artistas);
    }

    // GET: /Artista/Criar
    [HttpGet]
    public async Task<IActionResult> Criar()
    {
        await CarregarPerfilAdminAsync();
        var model = new NovoArtistaViewModel();
        await CarregarGenerosAsync(model);
        return View(model);
    }

    // POST: /Artista/Criar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(NovoArtistaViewModel model)
    {
        await CarregarPerfilAdminAsync();

        if (!ModelState.IsValid)
        {
            await CarregarGenerosAsync(model);
            return View(model);
        }

        // Regra CHECK CK_Artistas_Inativacao do DDL
        bool inativar = model.Status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(model.MotivoInativacao) || model.PrazoInativacao == null))
        {
            ViewBag.Erro = "Ao cadastrar um artista como Inativo, o Motivo e o Prazo de Inativação são obrigatórios.";
            await CarregarGenerosAsync(model);
            return View(model);
        }

        // Salva a imagem localmente em wwwroot/img/artistas se enviada (até 5 MB)
        if (model.FotoArtista != null && model.FotoArtista.Length > 0)
        {
            if (model.FotoArtista.Length > 5 * 1024 * 1024)
            {
                ViewBag.Erro = "A foto do artista deve ter no máximo 5 MB.";
                await CarregarGenerosAsync(model);
                return View(model);
            }

            var pastaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "artistas");
            Directory.CreateDirectory(pastaDestino);

            var extensao = Path.GetExtension(model.FotoArtista.FileName);
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            using var stream = new FileStream(caminhoCompleto, FileMode.Create);
            await model.FotoArtista.CopyToAsync(stream);
        }

        var novoArtista = new Artistas
        {
            NomeArtista = model.NomeArtistico.Trim(),
            Biografia = string.IsNullOrWhiteSpace(model.Biografia) ? null : model.Biografia.Trim(),
            DataCriacaoArtista = DateTime.Now,
            InativarArtista = inativar,
            MotivoInativacao = inativar ? model.MotivoInativacao?.Trim() : null,
            PrazoInativacao = inativar ? model.PrazoInativacao : null
        };

        _context.Artistas.Add(novoArtista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista \"{novoArtista.NomeArtista}\" cadastrado com sucesso!";
        return RedirectToAction(nameof(Listar));
    }

    // GET: /Artista/Editar/1
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        await CarregarPerfilAdminAsync();

        var artista = await _context.Artistas
            .Include(a => a.ArtistaMusica)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        var viewModel = new EditarArtistaViewModel
        {
            IdArtista = artista.IdArtista,
            NomeArtista = artista.NomeArtista,
            Biografia = artista.Biografia,
            DataCriacaoArtista = artista.DataCriacaoArtista,
            TotalMusicas = artista.ArtistaMusica.Count,
            Status = artista.InativarArtista ? "inativo" : "ativo",
            MotivoInativacao = artista.MotivoInativacao,
            PrazoInativacao = artista.PrazoInativacao
        };

        return View(viewModel);
    }

    // POST: /Artista/Editar/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EditarArtistaViewModel model)
    {
        await CarregarPerfilAdminAsync();

        var artista = await _context.Artistas
            .Include(a => a.ArtistaMusica)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        model.IdArtista = artista.IdArtista;
        model.DataCriacaoArtista = artista.DataCriacaoArtista;
        model.TotalMusicas = artista.ArtistaMusica.Count;

        if (!ModelState.IsValid)
            return View(model);

        // Regra CHECK CK_Artistas_Inativacao do DDL
        bool inativar = model.Status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(model.MotivoInativacao) || model.PrazoInativacao == null))
        {
            ViewBag.Erro = "Ao inativar um artista, o Motivo e o Prazo de Inativação são obrigatórios.";
            return View(model);
        }

        artista.NomeArtista = model.NomeArtista.Trim();
        artista.Biografia = string.IsNullOrWhiteSpace(model.Biografia) ? null : model.Biografia.Trim();
        artista.InativarArtista = inativar;
        artista.MotivoInativacao = inativar ? model.MotivoInativacao?.Trim() : null;
        artista.PrazoInativacao = inativar ? model.PrazoInativacao : null;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Alterações do artista salvas com sucesso!";
        return RedirectToAction(nameof(Editar), new { id = artista.IdArtista });
    }

    // POST: /Artista/Excluir/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artistas
            .Include(a => a.ArtistaMusica)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        if (artista.ArtistaMusica.Any())
        {
            TempData["Erro"] = "Não é possível excluir um artista que possui músicas vinculadas. Inative-o em vez de excluir.";
            return RedirectToAction(nameof(Editar), new { id = artista.IdArtista });
        }

        _context.Artistas.Remove(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista excluído permanentemente.";
        return RedirectToAction(nameof(Listar));
    }
}