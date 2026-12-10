using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Admin -> Redireciona para /Admin/Inicio
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Inicio));
    }

    // GET: /Admin/Inicio
    [HttpGet]
    public async Task<IActionResult> Inicio()
    {
        // dados do admin para o cabeçalho e saudação
        var admin = await _context.Usuario
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Tipo == "A" && !u.ExcluirUsuario);

        string nomeCompletoAdmin = admin?.Nome ?? "Administrador";
        string primeiroNome = nomeCompletoAdmin.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "Administrador";

        ViewBag.AdminNome = nomeCompletoAdmin;
        ViewBag.AdminFoto = !string.IsNullOrWhiteSpace(admin?.CaminhoFoto)
            ? admin.CaminhoFoto
            : "/img/Perfil de Rafael.png";

        // consultas do banco de dados
        var queryUsuarios = _context.Usuario.AsNoTracking().Where(u => !u.ExcluirUsuario);
        int usuariosAtivos = await queryUsuarios.CountAsync(u => !u.InativarUsuario);
        int usuariosInativos = await queryUsuarios.CountAsync(u => u.InativarUsuario);

        var queryMusicas = _context.Musica.AsNoTracking();
        int musicasAtivas = await queryMusicas.CountAsync(m => !m.InativarMusica);
        int musicasInativas = await queryMusicas.CountAsync(m => m.InativarMusica);

        var queryArtistas = _context.Artistas.AsNoTracking();
        int artistasAtivos = await queryArtistas.CountAsync(a => !a.InativarArtista);
        int artistasInativos = await queryArtistas.CountAsync(a => a.InativarArtista);

     //ultimos cadasstros recentes
        var cadastrosRecentes = await queryUsuarios
            .OrderByDescending(u => u.DataCadastro)
            .ThenByDescending(u => u.IdUsuario)
            .Take(4)
            .ToListAsync();

        var viewModel = new AdminInicioViewModel
        {
            PrimeiroNomeAdmin = primeiroNome,

            TotalUsuarios = usuariosAtivos + usuariosInativos,
            UsuariosAtivos = usuariosAtivos,
            UsuariosInativos = usuariosInativos,

            TotalMusicas = musicasAtivas + musicasInativas,
            MusicasAtivas = musicasAtivas,
            MusicasInativas = musicasInativas,

            TotalArtistas = artistasAtivos + artistasInativos,
            ArtistasAtivos = artistasAtivos,
            ArtistasInativos = artistasInativos,

            CadastrosRecentes = cadastrosRecentes
        };

        return View(viewModel);
    }
}