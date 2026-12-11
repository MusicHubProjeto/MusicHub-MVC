using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class MusicaController : Controller
{
    private readonly AppDbContext _context;

    public MusicaController(AppDbContext context)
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

    private async Task CarregarListasSelecaoAsync(EditarMusicaViewModel model)
    {
        model.ArtistasDisponiveis = await _context.Artistas
            .AsNoTracking()
            .OrderBy(a => a.NomeArtista)
            .Select(a => new SelectListItem
            {
                Value = a.IdArtista.ToString(),
                Text = a.NomeArtista
            })
            .ToListAsync();

        model.GenerosDisponiveis = await _context.Genero
            .AsNoTracking()
            .OrderBy(g => g.NomeGenero)
            .Select(g => new SelectListItem
            {
                Value = g.IdGenero.ToString(),
                Text = g.NomeGenero
            })
            .ToListAsync();
    }

    // GET: /Musica
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var primeiraMusica = await _context.Musica
            .OrderBy(m => m.IdMusica)
            .FirstOrDefaultAsync();

        if (primeiraMusica == null)
            return NotFound("Nenhuma música cadastrada no banco de dados.");

        return RedirectToAction(nameof(Editar), new { id = primeiraMusica.IdMusica });
    }

    // Limite de upload da tela Nova música (áudio até 50 MB + capa até 5 MB)
private const long LimiteRequisicaoCriar = 60 * 1024 * 1024;

private async Task CarregarListasCriarAsync()
{
    ViewBag.Artistas = await _context.Artistas
        .AsNoTracking()
        .OrderBy(a => a.NomeArtista)
        .Select(a => new SelectListItem { Value = a.IdArtista.ToString(), Text = a.NomeArtista })
        .ToListAsync();

    ViewBag.Generos = await _context.Genero
        .AsNoTracking()
        .OrderBy(g => g.NomeGenero)
        .Select(g => new SelectListItem { Value = g.IdGenero.ToString(), Text = g.NomeGenero })
        .ToListAsync();
}

// GET: /Musica/Criar
[HttpGet]
public async Task<IActionResult> Criar()
{
    await CarregarPerfilAdminAsync();
    await CarregarListasCriarAsync();
    return View();
}

// POST: /Musica/Criar
[HttpPost]
[ValidateAntiForgeryToken]
[RequestSizeLimit(LimiteRequisicaoCriar)]
[RequestFormLimits(MultipartBodyLengthLimit = LimiteRequisicaoCriar)]
public async Task<IActionResult> Criar(
    string? titulo,
    int? idArtista,
    string? album,              // ainda não existe coluna no banco
    int? idGenero,
    DateOnly? lancamento,       // ainda não existe coluna no banco
    string? status,
    int? duracaoSegundos,
    IFormFile? arquivoAudio,
    IFormFile? capa)
{
    await CarregarPerfilAdminAsync();

    titulo = titulo?.Trim() ?? "";
    status = status == "ativo" ? "ativo" : "inativo";

    // Devolve o formulário preenchido quando algo dá errado
    async Task<IActionResult> Reexibir(string erro)
    {
        ViewBag.Titulo = titulo;
        ViewBag.Album = album;
        ViewBag.IdArtista = idArtista?.ToString();
        ViewBag.IdGenero = idGenero?.ToString();
        ViewBag.Lancamento = lancamento?.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.Erro = erro;
        await CarregarListasCriarAsync();
        return View();
    }

    // Título
    if (titulo.Length == 0)
        return await Reexibir("O título da música é obrigatório.");
    if (titulo.Length > 200)
        return await Reexibir("O título deve ter no máximo 200 caracteres.");

    // Artista e gênero precisam existir
    if (idArtista == null || !await _context.Artistas.AnyAsync(a => a.IdArtista == idArtista.Value))
        return await Reexibir("Selecione um artista válido.");

    var genero = idGenero == null ? null : await _context.Genero.FindAsync(idGenero.Value);
    if (genero == null)
        return await Reexibir("Selecione um gênero válido.");

    // Arquivo de áudio (MP3, WAV ou FLAC, até 50 MB)
    if (arquivoAudio == null || arquivoAudio.Length == 0)
        return await Reexibir("Selecione o arquivo de áudio da música.");
    if (arquivoAudio.Length > 50 * 1024 * 1024)
        return await Reexibir("O arquivo de áudio deve ter no máximo 50 MB.");

    string extAudio = Path.GetExtension(arquivoAudio.FileName).ToLowerInvariant();
    if (extAudio is not (".mp3" or ".wav" or ".flac"))
        return await Reexibir("Formato de áudio inválido. Envie MP3, WAV ou FLAC.");

    // Capa (opcional, JPG ou PNG, até 5 MB)
    string? extCapa = null;
    if (capa != null && capa.Length > 0)
    {
        if (capa.Length > 5 * 1024 * 1024)
            return await Reexibir("A capa deve ter no máximo 5 MB.");

        extCapa = Path.GetExtension(capa.FileName).ToLowerInvariant();
        if (extCapa is not (".jpg" or ".jpeg" or ".png"))
            return await Reexibir("A capa deve ser uma imagem JPG ou PNG.");
    }

    // Salva os arquivos em wwwroot (áudio e capa usam o mesmo nome-base)
    string nomeBase = Guid.NewGuid().ToString("N");
    string raiz = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

    string pastaAudio = Path.Combine(raiz, "audio");
    Directory.CreateDirectory(pastaAudio);
    string caminhoFisicoAudio = Path.Combine(pastaAudio, nomeBase + extAudio);

    await using (var streamAudio = new FileStream(caminhoFisicoAudio, FileMode.Create))
    {
        await arquivoAudio.CopyToAsync(streamAudio);
    }

    string? caminhoFisicoCapa = null;
    if (capa != null && capa.Length > 0 && extCapa != null)
    {
        string pastaCapas = Path.Combine(raiz, "img", "capas");
        Directory.CreateDirectory(pastaCapas);
        caminhoFisicoCapa = Path.Combine(pastaCapas, nomeBase + extCapa);

        await using var streamCapa = new FileStream(caminhoFisicoCapa, FileMode.Create);
        await capa.CopyToAsync(streamCapa);
    }

    // CK_Musica_Inativacao: música inativa precisa de Motivo e Prazo
    bool inativar = status == "inativo";

    var musica = new Musica
    {
        Titulo = titulo,
        DuracaoSegundos = duracaoSegundos > 0 ? duracaoSegundos : null,
        CaminhoArquivo = $"/audio/{nomeBase}{extAudio}",
        InativarMusica = inativar,
        MotivoInativacao = inativar ? "Aguardando publicação" : null,
        PrazoInativacao = inativar ? DateOnly.FromDateTime(DateTime.Today.AddDays(30)) : null,
        ArtistaMusica = new ArtistaMusica { IdArtista = idArtista.Value, Principal = true }
    };
    musica.IdGenero.Add(genero);

    try
    {
        _context.Musica.Add(musica);
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateException)
    {
        // Não deixa arquivo órfão se o banco recusar
        if (System.IO.File.Exists(caminhoFisicoAudio)) System.IO.File.Delete(caminhoFisicoAudio);
        if (caminhoFisicoCapa != null && System.IO.File.Exists(caminhoFisicoCapa)) System.IO.File.Delete(caminhoFisicoCapa);

        return await Reexibir("Não foi possível cadastrar a música. Verifique os dados e tente novamente.");
    }

    TempData["Sucesso"] = $"Música \"{musica.Titulo}\" cadastrada com sucesso!";
    return RedirectToAction(nameof(Listar));
}

    // GET: /Musica/Editar/1
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        await CarregarPerfilAdminAsync();

        var musica = await _context.Musica
            .Include(m => m.ArtistaMusica)
            .Include(m => m.IdGenero)
            .Include(m => m.IdPlaylist)
            .Include(m => m.IdUsuario)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
            return NotFound();

        var generoPrincipal = musica.IdGenero.FirstOrDefault();

        var viewModel = new EditarMusicaViewModel
        {
            IdMusica = musica.IdMusica,
            Titulo = musica.Titulo,
            IdArtistaPrincipal = musica.ArtistaMusica?.IdArtista ?? 0,
            IdGenero = generoPrincipal?.IdGenero ?? 0,
            DuracaoSegundos = musica.DuracaoSegundos,
            CaminhoArquivo = musica.CaminhoArquivo,
            Status = musica.InativarMusica ? "inativo" : "ativo",
            MotivoInativacao = musica.MotivoInativacao,
            PrazoInativacao = musica.PrazoInativacao,
            TotalPlaylists = musica.IdPlaylist.Count,
            TotalFavoritos = musica.IdUsuario.Count
        };

        await CarregarListasSelecaoAsync(viewModel);
        return View(viewModel);
    }

    // POST: /Musica/Editar/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EditarMusicaViewModel model)
    {
        await CarregarPerfilAdminAsync();

        var musica = await _context.Musica
            .Include(m => m.ArtistaMusica)
            .Include(m => m.IdGenero)
            .Include(m => m.IdPlaylist)
            .Include(m => m.IdUsuario)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
            return NotFound();

        model.IdMusica = musica.IdMusica;
        model.TotalPlaylists = musica.IdPlaylist.Count;
        model.TotalFavoritos = musica.IdUsuario.Count;

        if (!ModelState.IsValid)
        {
            await CarregarListasSelecaoAsync(model);
            return View(model);
        }

        // Verifica unicidade de CaminhoArquivo (UQ_Musica_CaminhoArquivo)
        string caminhoLimpo = model.CaminhoArquivo.Trim();
        bool caminhoDuplicado = await _context.Musica
            .AnyAsync(m => m.CaminhoArquivo == caminhoLimpo && m.IdMusica != id);

        if (caminhoDuplicado)
        {
            ViewBag.Erro = "Este caminho de arquivo já está vinculado a outra música.";
            await CarregarListasSelecaoAsync(model);
            return View(model);
        }

        // Regra CHECK CK_Musica_Inativacao do DDL
        bool inativar = model.Status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(model.MotivoInativacao) || model.PrazoInativacao == null))
        {
            ViewBag.Erro = "Ao inativar uma música, o Motivo e o Prazo de Inativação são obrigatórios.";
            await CarregarListasSelecaoAsync(model);
            return View(model);
        }

        musica.Titulo = model.Titulo.Trim();
        musica.DuracaoSegundos = model.DuracaoSegundos;
        musica.CaminhoArquivo = caminhoLimpo;
        musica.InativarMusica = inativar;
        musica.MotivoInativacao = inativar ? model.MotivoInativacao?.Trim() : null;
        musica.PrazoInativacao = inativar ? model.PrazoInativacao : null;

        // Atualiza o Artista Principal na tabela associativa Artista_Musica
        if (model.IdArtistaPrincipal > 0)
        {
            if (musica.ArtistaMusica != null)
            {
                if (musica.ArtistaMusica.IdArtista != model.IdArtistaPrincipal)
                {
                    _context.ArtistaMusica.Remove(musica.ArtistaMusica);
                    musica.ArtistaMusica = new ArtistaMusica
                    {
                        IdArtista = model.IdArtistaPrincipal,
                        IdMusica = musica.IdMusica,
                        Principal = true
                    };
                }
                else
                {
                    musica.ArtistaMusica.Principal = true;
                }
            }
            else
            {
                musica.ArtistaMusica = new ArtistaMusica
                {
                    IdArtista = model.IdArtistaPrincipal,
                    IdMusica = musica.IdMusica,
                    Principal = true
                };
            }
        }

        // Atualiza o Gênero na tabela associativa Genero_Musica
        if (model.IdGenero > 0)
        {
            var generoSelecionado = await _context.Genero.FindAsync(model.IdGenero);
            if (generoSelecionado != null && !musica.IdGenero.Any(g => g.IdGenero == model.IdGenero))
            {
                musica.IdGenero.Clear();
                musica.IdGenero.Add(generoSelecionado);
            }
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Alterações da música salvas com sucesso!";
        return RedirectToAction(nameof(Editar), new { id = musica.IdMusica });
    }

    // POST: /Musica/Excluir/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var musica = await _context.Musica
            .Include(m => m.IdPlaylist)
            .Include(m => m.IdUsuario)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
            return NotFound();

        if (musica.IdPlaylist.Any() || musica.IdUsuario.Any())
        {
            TempData["Erro"] = "Não é possível excluir uma música que está em playlists ou favoritos de usuários. Inative-a em vez de excluir.";
            return RedirectToAction(nameof(Editar), new { id = musica.IdMusica });
        }

        _context.Musica.Remove(musica);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música excluída permanentemente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Musica/Listar
    [HttpGet]
    public async Task<IActionResult> Listar(
        string? busca,
        string? status,
        int? genero,
        int pagina = 1)
    {
        int quantidadePorPagina = 20;

        await CarregarPerfilAdminAsync();

        var consulta = _context.Musica
            .AsNoTracking()
            .Include(m => m.ArtistaMusica)
                .ThenInclude(am => am.IdArtistaNavigation)
            .Include(m => m.IdGenero)
            .AsQueryable();

        // Busca por título ou nome do artista
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(m =>
                m.Titulo.Contains(termo) ||
                (m.ArtistaMusica != null &&
                 m.ArtistaMusica.IdArtistaNavigation.NomeArtista.Contains(termo)));
        }

        // Filtro por status
        if (status == "ativas")
            consulta = consulta.Where(m => !m.InativarMusica);
        else if (status == "inativas")
            consulta = consulta.Where(m => m.InativarMusica);

        // Filtro por gênero
        if (genero.HasValue && genero.Value > 0)
            consulta = consulta.Where(m => m.IdGenero.Any(g => g.IdGenero == genero.Value));

        // Total filtrado, páginas e página atual
        int totalMusicas = await consulta.CountAsync();
        int totalPaginas = (int)Math.Ceiling(totalMusicas / (double)quantidadePorPagina);

        if (pagina < 1) pagina = 1;
        if (totalPaginas > 0 && pagina > totalPaginas) pagina = totalPaginas;

        var musicas = await consulta
            .OrderBy(m => m.Titulo)
            .Skip((pagina - 1) * quantidadePorPagina)
            .Take(quantidadePorPagina)
            .ToListAsync();

        // Métricas gerais dos cards (não mudam com busca/filtro)
        ViewBag.TotalGeral = await _context.Musica.CountAsync();
        ViewBag.MusicasAtivas = await _context.Musica.CountAsync(m => !m.InativarMusica);
        ViewBag.MusicasInativas = await _context.Musica.CountAsync(m => m.InativarMusica);

        // Lista de gêneros para o filtro
        ViewBag.Generos = await _context.Genero
            .AsNoTracking()
            .OrderBy(g => g.NomeGenero)
            .ToListAsync();

        // Informações para a View
        ViewBag.Busca = busca;
        ViewBag.Status = status ?? "todos";
        ViewBag.Genero = genero ?? 0;
        ViewBag.PaginaAtual = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalMusicas = totalMusicas;
        ViewBag.QuantidadePorPagina = quantidadePorPagina;

        return View(musicas);
    }

}