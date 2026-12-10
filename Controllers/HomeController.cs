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
    // Rotas do login do grupo. Se mudarem, é só trocar aqui.
    private const string UrlLogin = "/LoginCadastro/Index";
    private const string UrlCadastro = "/LoginCadastro/Index";

    private readonly IWebHostEnvironment _env;
    private readonly AppDbContext _context;

    public HomeController(IWebHostEnvironment env, AppDbContext context)
    {
        _env = env;
        _context = context;
    }

    /// <summary>
    /// Página inicial ("/"). Sem [Authorize] de propósito: a mesma URL atende o visitante
    /// e o usuário logado. É aqui que se decide qual Home mostrar.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return View("Index", await MontarHomeLogada());

        return View("Visitante", MontarHomeVisitante());
    }

    // ------------------------------------------------------------------
    // Montagem dos dados. Hoje são dados de exemplo; quando o banco estiver
    // ligado, é só trocar o conteúdo destes dois métodos por consultas.
    // ------------------------------------------------------------------

    private async Task<HomeViewModel> MontarHomeLogada()
    {
        var hora = DateTime.Now.Hour;
        var carrosseis = MontarCarrosseis(null);

        // Nome e foto do usuário vêm do BANCO (tabela Usuario), buscados pelo Id que está no cookie de login.
        var (nome, caminhoFoto) = await BuscarNomeEFoto();

        return new HomeViewModel
        {
            Saudacao = hora < 12 ? "Bom dia" : hora < 18 ? "Boa tarde" : "Boa noite",
            NomeCompleto = nome,
            PrimeiroNome = nome.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "",
            CaminhoFoto = caminhoFoto,
            Destaque = carrosseis[0].Itens[0],
            Carrosseis = carrosseis,
            Artistas = AmostraArtistas()
        };
    }

    /// <summary>
    /// Lê o Id do usuário no cookie (Claim NameIdentifier, gravada no login) e busca Nome e CaminhoFoto no banco.
    /// Se não achar (ou o banco estiver fora do ar), usa o nome que está no cookie.
    /// </summary>
    private async Task<(string Nome, string? CaminhoFoto)> BuscarNomeEFoto()
    {
        var nomeDoCookie = User.Identity?.Name ?? "";

        if (int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var idUsuario))
        {
            try
            {
                var usuario = await _context.Usuario
                    .AsNoTracking()
                    .Where(u => u.IdUsuario == idUsuario)
                    .Select(u => new { u.Nome, u.CaminhoFoto })
                    .FirstOrDefaultAsync();

                if (usuario != null)
                    return (usuario.Nome, usuario.CaminhoFoto);
            }
            catch (Exception)
            {
                // sem banco: segue com o nome do cookie
            }
        }

        return (nomeDoCookie, null);
    }

    private HomeViewModel MontarHomeVisitante()
    {
        return new HomeViewModel
        {
            Carrosseis = MontarCarrosseis(UrlLogin),
            Artistas = AmostraArtistas(),
            UrlLogin = UrlLogin,
            UrlCadastro = UrlCadastro
        };
    }

    /// <summary>
    /// Os 3 carrosséis de músicas (12 músicas diferentes em cada um, 36 no total).
    /// urlLogin só é informado para o visitante (o card vira link para o login).
    /// </summary>
    private static List<CarrosselMusicasViewModel> MontarCarrosseis(string? urlLogin) => new()
    {
        new() { Titulo = "A sua próxima obsessão", Subtitulo = "Músicas populares para todos os seus momentos.",
                Itens = Amostra(100, 12, 0),  Colunas = 4, UrlLogin = urlLogin },
        new() { Titulo = "Mais tocadas da semana", Subtitulo = "O que todo mundo está ouvindo.",
                Itens = Amostra(200, 12, 12), Colunas = 6, Pequeno = true, UrlLogin = urlLogin },
        new() { Titulo = "Novidades do dia", Subtitulo = "Acabaram de chegar.",
                Itens = Amostra(300, 12, 24), Colunas = 6, Pequeno = true, UrlLogin = urlLogin },
    };

    // ---------------------------- dados de exemplo ----------------------------

    // ---- MÚSICAS (uma linha por música). Para trocar/adicionar: título, artista e imagem em wwwroot/img.
    private static readonly (string Titulo, string Artista, string Capa)[] Catalogo =
    {
        ("Acordando o Prédio",   "Luan Santana",         "/img/capa-Acordando.png"),
        ("Aquela Pessoa",        "Henrique & Juliano",   "/img/capa-AquelaPessoa.png"),
        ("Back to Black",        "Amy Winehouse",        "/img/capa-BackToBlack.png"),
        ("Thriller",             "Michael Jackson",      "/img/capa-Thriller.png"),
        ("Starboy",              "The Weeknd",           "/img/capa-Starboy.png"),
        ("Saturn",               "SZA",                  "/img/capa-Saturn.png"),
        ("Shut Up and Drive",    "Rihanna",              "/img/capa-Shutup.png"),
        ("Obsessed",             "Mariah Carey",         "/img/capa-Obsessed.png"),
        ("Foguete",              "Zé Neto & Cristiano",  "/img/capa-Foguete.png"),
        ("Assumi",               "Matheus & Kauan",      "/img/capa-Assumi.png"),
        ("Open the Tcheka",      "MC Lan",               "/img/capa-OpenTheTcheka.png"),
        ("Gaiola",               "MC Du Black",          "/img/capa-Gaiola.png"),

        ("Chicago",              "Michael Jackson",      "/img/capa-Chicago.png"),
        ("Sogrão",               "Luan Santana",         "/img/capa-Sograo.png"),
        ("Mar",                  "Luan Santana",         "/img/capa-Mar.png"),
        ("Cadeira",              "Matheus & Kauan",      "/img/capa-Cadeira.png"),
        ("Anjos",                "Jorge & Mateus",       "/img/capa-Anjos.png"),
        ("Durou",                "Péricles",             "/img/capa-Durou.png"),
        ("Gimme",                "Chris Brown",          "/img/capa-Gimme.png"),
        ("Rock That Body",       "Black Eyed Peas",      "/img/capa-Rock.png"),
        ("See You Again",        "Tyler, the Creator",   "/img/capa-Seeyou.png"),
        ("Swim",                 "Chase Atlantic",       "/img/capa-Swin.png"),
        ("Tam Tam",              "MC Fioti",             "/img/capa-Tamtam.png"),
        ("Tokyo Drift",          "Teriyaki Boyz",        "/img/capa-Tokyo.png"),

        ("Gangsta",              "Kehlani",              "/img/capa-Gangsta.png"),
        ("Passa",                "MC Liriinho",          "/img/capa-Passa.png"),
        ("Ex",                   "MC Leozin",            "/img/capa-Ex.png"),
        ("Corda",                "Menos é Mais",         "/img/capa-Corda.png"),
        ("Confia",               "Menos é Mais",         "/img/capa-Lapada.png"),
        ("Pescador",             "Menor MG",             "/img/capa-Pescador.png"),
        ("Pôr do Sol",           "Suel",                 "/img/capa-Vitamina.png"),
        ("Imagina Só",           "Artista MusicHub",     "/img/capa-Imagina.png"),
        ("Imprevisto",           "Artista MusicHub",     "/img/capa-Imprevisto.png"),
        ("Pirogada Quente",      "Artista MusicHub",     "/img/capa-Quente.png"),
        ("Girassol",             "Artista MusicHub",     "/img/capa-Girassol.png"),
        ("Escada",               "Artista MusicHub",     "/img/capa-Escada.png"),
        ("Tekit",                "Artista MusicHub",     "/img/capa-Tekit.png"),
        ("Tenta Acreditar",      "Artista MusicHub",     "/img/capa-TentaAcreditar.png"),
    };

    // ---- ARTISTAS (10): nome, gênero e foto em wwwroot/img
    private static readonly (string Nome, string Genero, string Foto)[] ArtistasCatalogo =
    {
        ("Luan Santana",         "Sertanejo",   "/img/artista-Luan.png"),
        ("Rihanna",              "Pop & R&B",   "/img/artista-Rihanna.png"),
        ("Michael Jackson",      "Pop",         "/img/artista-Michael.png"),
        ("Zé Neto & Cristiano",  "Sertanejo",   "/img/cantor1.png"),
        ("SZA",                  "R&B",         "/img/artista-Sza.png"),
        ("Beyoncé",              "Pop & R&B",   "/img/cantor2.png"),
        ("MC Lan",               "Funk",        "/img/artista-Lan.png"),
        ("Matheus & Kauan",      "Sertanejo",   "/img/artistas-MatheusKauan.png"),
        ("Anitta",               "Pop & Funk",  "/img/cantor3.png"),
        ("Justin Bieber",        "Pop",         "/img/artista-Justin.png"),
    };

    // idInicial: cada carrossel começa num Id diferente (100, 200, 300), então nenhuma música repete Id.
    // deslocamento: por qual música do catálogo o carrossel começa.
    private static List<CardMusica> Amostra(int idInicial, int quantidade, int deslocamento)
    {
        var lista = new List<CardMusica>();
        for (var i = 0; i < quantidade; i++)
        {
            var m = Catalogo[(i + deslocamento) % Catalogo.Length];
            lista.Add(new CardMusica { Id = idInicial + i, Titulo = m.Titulo, Artista = m.Artista, Capa = m.Capa });
        }
        return lista;
    }

    private static List<CardArtista> AmostraArtistas()
    {
        return ArtistasCatalogo
            .Select((a, i) => new CardArtista { Id = i + 1, Nome = a.Nome, Genero = a.Genero, Foto = a.Foto })
            .ToList();
    }

    // ------------------------------------------------------------------
    // SÓ PARA TESTAR enquanto o login do grupo não está pronto.
    // Só funcionam em Development. Apague estes dois métodos depois.
    //   /Home/EntrarTeste  -> finge um usuário logado e volta para a Home
    //   /Home/SairTeste    -> desloga
    // ------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> EntrarTeste()
    {
        if (!_env.IsDevelopment()) return NotFound();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "0"),   // 0 = não existe no banco, então a Home usa o nome do cookie,
            new(ClaimTypes.Name, "Ana Souza"),
            new(ClaimTypes.Role, "Ouvinte")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> SairTeste()
    {
        if (!_env.IsDevelopment()) return NotFound();

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
