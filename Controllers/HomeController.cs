
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class HomeController : Controller
{
    private const string UrlLogin = "/LoginCadastro/Index";
    private const string UrlCadastro = "/LoginCadastro/Index";

    private readonly IWebHostEnvironment _env;
    private readonly AppDbContext _context;

    public HomeController(IWebHostEnvironment env, AppDbContext context)
    {
        _env = env;
        _context = context;
    }

    // ============================================================
    // PÁGINA INICIAL
    // ============================================================

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return View("Index", await MontarHomeLogada());
        }

        return View("Visitante", await MontarHomeVisitante());
    }

    public IActionResult SobreNos()
    {
        return View();
    }

    // ============================================================
    // BUSCAR MÚSICAS NO BANCO
    // ============================================================

    private async Task<List<CardMusica>> BuscarMusicas()
    {
        return await _context.Musica
            .AsNoTracking()
            .Where(m => !m.InativarMusica)
            .OrderBy(m => m.IdMusica)
            .Select(m => new CardMusica
            {
                Id = m.IdMusica,

                Titulo = m.Titulo,

                Artista = m.ArtistaMusica != null
                    ? m.ArtistaMusica.IdArtistaNavigation.NomeArtista
                    : "Artista não informado",

                // Busca a capa cadastrada no SQL
                Capa = m.CaminhoArquivo
            })
            .ToListAsync();
    }

    // ============================================================
    // BUSCAR ARTISTAS NO BANCO
    // ============================================================


private async Task<List<CardArtista>> BuscarArtistas()
{
    var artistas = await _context.Artistas
        .AsNoTracking()
        .Where(a => !a.InativarArtista)
        .Select(a => new
        {
            a.IdArtista,
            a.NomeArtista,

            Genero = a.ArtistaMusica
                .SelectMany(am => am.IdMusicaNavigation.IdGenero)
                .Select(g => g.NomeGenero)
                .FirstOrDefault() ?? "Gênero não informado"
        })
        .ToListAsync();

    var imagens = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase)
    {
        ["Luan Santana"] = "/img/artista-Luan.png",
        ["Michael Jackson"] = "/img/artista-Michael.png",
        ["SZA"] = "/img/artista-Sza.png",
        ["Rihanna"] = "/img/artista-Rihanna.png",
        ["Matheus & Kauan"] = "/img/artistas-MatheusKauan.png",
        ["MC Lan"] = "/img/artista-Lan.png",
        ["Justin Bieber"] = "/img/artista-Justin.png"
    };

    return artistas
        .Where(a => imagens.ContainsKey(a.NomeArtista))
        .Select(a => new CardArtista
        {
            Id = a.IdArtista,
            Nome = a.NomeArtista,
            Genero = string.IsNullOrWhiteSpace(a.Genero)
            ? a.NomeArtista == "Justin Bieber"
            ? "Pop"
            : "Gênero não informado"
            : a.Genero,
            Foto = imagens[a.NomeArtista]
        })
        .ToList();
}
    

    // ============================================================
    // MONTAR CARROSSÉIS
    // ============================================================

    private static List<CarrosselMusicasViewModel> MontarCarrosseis(
        List<CardMusica> musicas,
        string? urlLogin)
    {
        return new List<CarrosselMusicasViewModel>
        {
            new()
            {
                Titulo = "A sua próxima obsessão",
                Subtitulo = "Músicas populares para todos os seus momentos.",
                Itens = musicas.Take(12).ToList(),
                Colunas = 4,
                UrlLogin = urlLogin
            },

            new()
            {
                Titulo = "Mais tocadas da semana",
                Subtitulo = "O que todo mundo está ouvindo.",
                Itens = musicas.Skip(12).Take(12).ToList(),
                Colunas = 6,
                Pequeno = true,
                UrlLogin = urlLogin
            },

            new()
            {
                Titulo = "Novidades do dia",
                Subtitulo = "Acabaram de chegar.",
                Itens = musicas.Skip(24).Take(12).ToList(),
                Colunas = 6,
                Pequeno = true,
                UrlLogin = urlLogin
            }
        };
    }

    // ============================================================
    // HOME DO USUÁRIO LOGADO
    // ============================================================

    private async Task<HomeViewModel> MontarHomeLogada()
    {
        var hora = DateTime.Now.Hour;

        var musicas = await BuscarMusicas();
        var artistas = await BuscarArtistas();

        var carrosseis = MontarCarrosseis(musicas, null);

        var (nome, caminhoFoto) = await BuscarNomeEFoto();

        return new HomeViewModel
        {
            Saudacao = hora < 12
                ? "Bom dia"
                : hora < 18
                    ? "Boa tarde"
                    : "Boa noite",

            NomeCompleto = nome,

            PrimeiroNome = nome
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault() ?? "",

            CaminhoFoto = caminhoFoto,

            Destaque = carrosseis
                .FirstOrDefault()?
                .Itens.FirstOrDefault(),

            Carrosseis = carrosseis,

            Artistas = artistas
        };
    }

    // ============================================================
    // BUSCAR NOME E FOTO DO USUÁRIO
    // ============================================================

    private async Task<(string Nome, string? CaminhoFoto)> BuscarNomeEFoto()
    {
        var nomeDoCookie = User.Identity?.Name ?? "";

        if (int.TryParse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            out var idUsuario))
        {
            try
            {
                var usuario = await _context.Usuario
                    .AsNoTracking()
                    .Where(u => u.IdUsuario == idUsuario)
                    .Select(u => new
                    {
                        u.Nome,
                        u.CaminhoFoto
                    })
                    .FirstOrDefaultAsync();

                if (usuario != null)
                {
                    return (usuario.Nome, usuario.CaminhoFoto);
                }
            }
            catch (Exception)
            {
                // Utiliza o nome do cookie caso a consulta falhe.
            }
        }

        return (nomeDoCookie, null);
    }

    // ============================================================
// SUGESTÕES DA BARRA DE BUSCA
// ============================================================

[HttpGet]
public async Task<IActionResult> Sugestoes(string? termo)
{
    termo = termo?.Trim();

    if (string.IsNullOrEmpty(termo) || termo.Length < 2)
        return Json(new List<object>());

    var resultados = await _context.Musica
        .AsNoTracking()
        .Where(m => !m.InativarMusica &&
            (m.Titulo.Contains(termo) ||
             (m.ArtistaMusica != null &&
              m.ArtistaMusica.IdArtistaNavigation.NomeArtista.Contains(termo))))
        .OrderBy(m => m.Titulo)
        .Take(6)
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

    return Json(resultados);
}

    // ============================================================
    // HOME DO VISITANTE
    // ============================================================

    private async Task<HomeViewModel> MontarHomeVisitante()
    {
        var musicas = await BuscarMusicas();
        var artistas = await BuscarArtistas();

        return new HomeViewModel
        {
            Carrosseis = MontarCarrosseis(musicas, UrlLogin),

            Artistas = artistas,

            UrlLogin = UrlLogin,

            UrlCadastro = UrlCadastro
        };
    }

    // ============================================================
    // LOGIN DE TESTE - SOMENTE DESENVOLVIMENTO
    // ============================================================

    [HttpGet]
    public async Task<IActionResult> EntrarTeste()
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "0"),   
            new(ClaimTypes.Name, "Ana Souza"),
            new(ClaimTypes.Role, "Ouvinte")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity)
        );

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> SairTeste()
    {
        if (!_env.IsDevelopment())
            return NotFound();

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction(nameof(Index));
    }



    // ============================================================
    // ERRO
    // ============================================================

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true
    )]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
