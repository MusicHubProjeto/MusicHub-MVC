using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

[Authorize(Roles = "Ouvinte")]

public class BibliotecaController : Controller
{
    private readonly AppDbContext _context;

    public BibliotecaController(AppDbContext context)
    {
        _context = context;
    }

    // Lê o IdUsuario gravado no cookie de login (ClaimTypes.NameIdentifier).
    // Se o seu login grava de outro jeito, troque só o corpo deste método.
    private int ObterIdUsuario()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    // ---------------------------------------------------------------
    // GET: /Biblioteca  -> lista as playlists do usuário + card Favoritas
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index(string? busca, string ordem = "recentes")
    {
        int idUsuario = ObterIdUsuario();

        var consulta = _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdUsuario == idUsuario);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            consulta = consulta.Where(p => p.NomePlaylist.Contains(termo));
        }

        consulta = ordem switch
        {
            "antigas" => consulta.OrderBy(p => p.DataCriacaoPlaylist),
            "alfabetica" => consulta.OrderBy(p => p.NomePlaylist),
            _ => consulta.OrderByDescending(p => p.DataCriacaoPlaylist)
        };

        var playlists = await consulta
            .Select(p => new PlaylistCardViewModel
            {
                IdPlaylist = p.IdPlaylist,
                Nome = p.NomePlaylist,
                TotalMusicas = p.IdMusica.Count
            })
            .ToListAsync();

        int totalFavoritas = await _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario)
            .SelectMany(u => u.IdMusica)
            .CountAsync();

        var model = new BibliotecaIndexViewModel
        {
            Playlists = playlists,
            TotalFavoritas = totalFavoritas,
            Busca = busca,
            Ordem = ordem
        };

        return View(model);
    }

    // ---------------------------------------------------------------
    // GET: /Biblioteca/Favoritas  -> músicas da tabela FavoritarMusica
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Favoritas(string? busca, string ordem = "titulo")
    {
        int idUsuario = ObterIdUsuario();

        var daLista = _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario)
            .SelectMany(u => u.IdMusica);

        var model = await MontarViewModelAsync(daLista, 0, "Favoritas", true, busca, ordem);

        return View("Playlist", model);
    }

    // ---------------------------------------------------------------
    // GET: /Biblioteca/Playlist/5  -> músicas de uma playlist do usuário
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Playlist(int id, string? busca, string ordem = "titulo")
    {
        int idUsuario = ObterIdUsuario();

        var playlist = await _context.Playlist
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPlaylist == id && p.IdUsuario == idUsuario);

        if (playlist == null)
            return NotFound();

        var daLista = _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdPlaylist == id)
            .SelectMany(p => p.IdMusica);

        var model = await MontarViewModelAsync(
            daLista, playlist.IdPlaylist, playlist.NomePlaylist, false, busca, ordem);

        return View(model);
    }

    // ---------------------------------------------------------------
    // GET: busca ao vivo (dropdown) para adicionar músicas na playlist.
    // idPlaylist = 0 significa a página de Favoritas.
    // ---------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> BuscarMusicas(int idPlaylist, string? termo)
    {
        termo = termo?.Trim();

        if (string.IsNullOrEmpty(termo) || termo.Length < 2)
            return Json(new List<object>());

        int idUsuario = ObterIdUsuario();
        List<int> idsNaLista;

        if (idPlaylist == 0) // página de Favoritas
        {
            idsNaLista = await _context.Usuario
                .Where(u => u.IdUsuario == idUsuario)
                .SelectMany(u => u.IdMusica)
                .Select(m => m.IdMusica)
                .ToListAsync();
        }
        else
        {
            bool dono = await _context.Playlist
                .AnyAsync(p => p.IdPlaylist == idPlaylist && p.IdUsuario == idUsuario);

            if (!dono)
                return NotFound();

            idsNaLista = await _context.Playlist
                .Where(p => p.IdPlaylist == idPlaylist)
                .SelectMany(p => p.IdMusica)
                .Select(m => m.IdMusica)
                .ToListAsync();
        }

        var resultados = await _context.Musica
            .AsNoTracking()
            .Where(m => !m.InativarMusica &&
                (m.Titulo.Contains(termo) ||
                 (m.ArtistaMusica != null &&
                  m.ArtistaMusica.IdArtistaNavigation.NomeArtista.Contains(termo))))
            .OrderBy(m => m.Titulo)
            .Take(8)
            .Select(m => new
            {
                id = m.IdMusica,
                titulo = m.Titulo,
                artista = m.ArtistaMusica != null
                    ? m.ArtistaMusica.IdArtistaNavigation.NomeArtista
                    : "Artista não informado",
                capa = m.CaminhoArquivo
            })
            .ToListAsync();

        return Json(resultados.Select(m => new
        {
            m.id,
            m.titulo,
            m.artista,
            capa = ResolverCapa(m.capa),
            jaAdicionada = idsNaLista.Contains(m.id)
        }));
    }

    // ---------------------------------------------------------------
    // POST: criar playlist
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarPlaylist(string? nome)
    {
        int idUsuario = ObterIdUsuario();
        nome = (nome ?? "").Trim();

        if (nome.Length == 0 || nome.Length > 100)
        {
            TempData["Erro"] = "Informe um nome de até 100 caracteres.";
            return RedirectToAction(nameof(Index));
        }

        if (nome.Equals("Favoritas", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Erro"] = "O nome \"Favoritas\" é reservado.";
            return RedirectToAction(nameof(Index));
        }

        bool existe = await _context.Playlist
            .AnyAsync(p => p.IdUsuario == idUsuario && p.NomePlaylist == nome);

        if (existe)
        {
            TempData["Erro"] = "Você já tem uma playlist com esse nome.";
            return RedirectToAction(nameof(Index));
        }

        var nova = new Playlist
        {
            NomePlaylist = nome,
            IdUsuario = idUsuario
        };

        _context.Playlist.Add(nova);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist criada! Busque músicas para adicionar.";
        return RedirectToAction(nameof(Playlist), new { id = nova.IdPlaylist });
    }

    // ---------------------------------------------------------------
    // POST: renomear playlist
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RenomearPlaylist(int idPlaylist, string? nome)
    {
        int idUsuario = ObterIdUsuario();
        nome = (nome ?? "").Trim();

        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdUsuario == idUsuario);

        if (playlist == null)
            return NotFound();

        if (nome.Length == 0 || nome.Length > 100)
        {
            TempData["Erro"] = "Informe um nome de até 100 caracteres.";
            return RedirectToAction(nameof(Playlist), new { id = idPlaylist });
        }

        if (nome.Equals("Favoritas", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Erro"] = "O nome \"Favoritas\" é reservado.";
            return RedirectToAction(nameof(Playlist), new { id = idPlaylist });
        }

        bool existe = await _context.Playlist
            .AnyAsync(p => p.IdUsuario == idUsuario
                        && p.NomePlaylist == nome
                        && p.IdPlaylist != idPlaylist);

        if (existe)
        {
            TempData["Erro"] = "Você já tem outra playlist com esse nome.";
            return RedirectToAction(nameof(Playlist), new { id = idPlaylist });
        }

        playlist.NomePlaylist = nome;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist renomeada.";
        return RedirectToAction(nameof(Playlist), new { id = idPlaylist });
    }

    // ---------------------------------------------------------------
    // POST: excluir playlist (o banco apaga as linhas de PlaylistMusica
    // sozinho, por causa do ON DELETE CASCADE)
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirPlaylist(int idPlaylist)
    {
        int idUsuario = ObterIdUsuario();

        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdUsuario == idUsuario);

        if (playlist == null)
            return NotFound();

        _context.Playlist.Remove(playlist);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Playlist excluída.";
        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // POST: adicionar música numa playlist
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica, string? busca)
    {
        int idUsuario = ObterIdUsuario();

        var playlist = await _context.Playlist
            .Include(p => p.IdMusica)
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdUsuario == idUsuario);

        if (playlist == null)
            return NotFound();

        var musica = await _context.Musica
            .FirstOrDefaultAsync(m => m.IdMusica == idMusica && !m.InativarMusica);

        if (musica == null)
        {
            TempData["Erro"] = "Música não encontrada ou inativa.";
            return RedirectToAction(nameof(Playlist), new { id = idPlaylist, busca });
        }

        if (!playlist.IdMusica.Any(m => m.IdMusica == idMusica))
        {
            playlist.IdMusica.Add(musica);
            await _context.SaveChangesAsync();
        }

        TempData["Sucesso"] = $"\"{musica.Titulo}\" adicionada à playlist.";
        return RedirectToAction(nameof(Playlist), new { id = idPlaylist, busca });
    }

    // ---------------------------------------------------------------
    // POST: remover música de uma playlist
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(int idPlaylist, int idMusica)
    {
        int idUsuario = ObterIdUsuario();

        var playlist = await _context.Playlist
            .Include(p => p.IdMusica)
            .FirstOrDefaultAsync(p => p.IdPlaylist == idPlaylist && p.IdUsuario == idUsuario);

        if (playlist == null)
            return NotFound();

        var musica = playlist.IdMusica.FirstOrDefault(m => m.IdMusica == idMusica);

        if (musica != null)
        {
            playlist.IdMusica.Remove(musica);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Música removida da playlist.";
        }

        return RedirectToAction(nameof(Playlist), new { id = idPlaylist });
    }

    // ---------------------------------------------------------------
    // POST: favoritar música
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FavoritarMusica(int idMusica, string? busca)
    {
        int idUsuario = ObterIdUsuario();

        var usuario = await _context.Usuario
            .Include(u => u.IdMusica)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return NotFound();

        var musica = await _context.Musica
            .FirstOrDefaultAsync(m => m.IdMusica == idMusica && !m.InativarMusica);

        if (musica == null)
        {
            TempData["Erro"] = "Música não encontrada ou inativa.";
            return RedirectToAction(nameof(Favoritas), new { busca });
        }

        if (!usuario.IdMusica.Any(m => m.IdMusica == idMusica))
        {
            usuario.IdMusica.Add(musica);
            await _context.SaveChangesAsync();
        }

        TempData["Sucesso"] = $"\"{musica.Titulo}\" adicionada às favoritas.";
        return RedirectToAction(nameof(Favoritas), new { busca });
    }

    // ---------------------------------------------------------------
    // POST: desfavoritar música
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DesfavoritarMusica(int idMusica)
    {
        int idUsuario = ObterIdUsuario();

        var usuario = await _context.Usuario
            .Include(u => u.IdMusica)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return NotFound();

        var musica = usuario.IdMusica.FirstOrDefault(m => m.IdMusica == idMusica);

        if (musica != null)
        {
            usuario.IdMusica.Remove(musica);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Música removida das favoritas.";
        }

        return RedirectToAction(nameof(Favoritas));
    }

    // ---------------------------------------------------------------
    // Descobre a capa da música: se o caminho já é uma imagem usa ele;
    // se é um áudio (/audio/abc.mp3) procura /img/capas/abc.png|jpg|jpeg
    // ---------------------------------------------------------------
    private string? ResolverCapa(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho))
            return null;

        caminho = caminho.Trim();
        string extensao = Path.GetExtension(caminho).ToLowerInvariant();

        if (extensao is ".png" or ".jpg" or ".jpeg" or ".webp" or ".svg")
            return caminho;

        string nomeBase = Path.GetFileNameWithoutExtension(caminho);

        foreach (var ext in new[] { ".png", ".jpg", ".jpeg" })
        {
            string arquivo = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "img", "capas", nomeBase + ext);

            if (System.IO.File.Exists(arquivo))
                return "/img/capas/" + nomeBase + ext;
        }

        return null;
    }

    // ---------------------------------------------------------------
    // Monta o ViewModel da página de lista (usado por Favoritas e Playlist)
    // ---------------------------------------------------------------
    private async Task<PlaylistViewModel> MontarViewModelAsync(
        IQueryable<Musica> daLista,
        int idPlaylist,
        string nome,
        bool ehFavoritas,
        string? busca,
        string ordem)
    {
        // Ordena antes de projetar (o EF traduz melhor assim)
        IQueryable<Musica> ordenada = ordem == "artista"
            ? daLista.OrderBy(m => m.ArtistaMusica!.IdArtistaNavigation.NomeArtista).ThenBy(m => m.Titulo)
            : daLista.OrderBy(m => m.Titulo);

        var musicas = await ordenada
            .Select(m => new MusicaLinhaViewModel
            {
                IdMusica = m.IdMusica,
                Titulo = m.Titulo,
                Artista = m.ArtistaMusica != null
                    ? m.ArtistaMusica.IdArtistaNavigation.NomeArtista
                    : "Artista desconhecido",
                Capa = m.CaminhoArquivo
            })
            .ToListAsync();

        foreach (var m in musicas)
            m.Capa = ResolverCapa(m.Capa);

        // Resultado da busca para adicionar: só músicas ativas que ainda não estão na lista
        var resultados = new List<MusicaLinhaViewModel>();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim();
            var idsNaLista = daLista.Select(m => m.IdMusica);

            resultados = await _context.Musica
                .AsNoTracking()
                .Where(m => !m.InativarMusica
                    && !idsNaLista.Contains(m.IdMusica)
                    && (m.Titulo.Contains(termo)
                        || (m.ArtistaMusica != null
                            && m.ArtistaMusica.IdArtistaNavigation.NomeArtista.Contains(termo))))
                .OrderBy(m => m.Titulo)
                .Take(20)
                .Select(m => new MusicaLinhaViewModel
                {
                    IdMusica = m.IdMusica,
                    Titulo = m.Titulo,
                    Artista = m.ArtistaMusica != null
                        ? m.ArtistaMusica.IdArtistaNavigation.NomeArtista
                        : "Artista desconhecido",
                    Capa = m.CaminhoArquivo
                })
                .ToListAsync();

            foreach (var m in resultados)
                m.Capa = ResolverCapa(m.Capa);
        }

        return new PlaylistViewModel
        {
            IdPlaylist = idPlaylist,
            Nome = nome,
            EhFavoritas = ehFavoritas,
            Busca = busca,
            Ordem = ordem,
            Musicas = musicas,
            Resultados = resultados
        };
    }
}