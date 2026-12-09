using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    public UsuarioController(AppDbContext context)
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

    // GET: /Usuario
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Listar));
    }

    // GET: /Usuario/Listar
    [HttpGet]
    public async Task<IActionResult> Listar(
        string? busca,
        string? status,
        int page = 1)
    {
        await CarregarPerfilAdminAsync();

        int pageSize = 20;

        var consulta = _context.Usuario
            .AsNoTracking()
            .Where(u => !u.ExcluirUsuario);

        ViewBag.Total = await consulta.CountAsync();
        ViewBag.Ativos = await consulta.CountAsync(u => !u.InativarUsuario);
        ViewBag.Inativos = await consulta.CountAsync(u => u.InativarUsuario);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca));
        }

        if (status == "ativos")
        {
            consulta = consulta.Where(u => !u.InativarUsuario);
        }
        else if (status == "inativos")
        {
            consulta = consulta.Where(u => u.InativarUsuario);
        }

        int totalFiltrado = await consulta.CountAsync();
        int totalPaginas = (int)Math.Ceiling(totalFiltrado / (double)pageSize);

        if (totalPaginas == 0) totalPaginas = 1;
        if (page < 1) page = 1;
        else if (page > totalPaginas) page = totalPaginas;

        ViewBag.Busca = busca;
        ViewBag.Status = status ?? "todos";
        ViewBag.TotalFiltrado = totalFiltrado;
        ViewBag.PaginaAtual = page;
        ViewBag.TotalPaginas = totalPaginas;

        var usuarios = await consulta
            .OrderBy(u => u.Nome)
            .ThenBy(u => u.IdUsuario)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return View(usuarios);
    }

    // GET: /Usuario/Editar/1
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        await CarregarPerfilAdminAsync();

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !u.ExcluirUsuario);

        if (usuario == null)
            return NotFound();

        var viewModel = new EditarUsuarioViewModel
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Tipo = usuario.Tipo,
            DataCadastro = usuario.DataCadastro,
            Status = usuario.InativarUsuario ? "inativo" : "ativo",
            MotivoInativacao = usuario.MotivoInativacao,
            PrazoInativacao = usuario.PrazoInativacao
        };

        return View(viewModel);
    }

    // POST: /Usuario/Editar/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EditarUsuarioViewModel model)
    {
        await CarregarPerfilAdminAsync();

        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !u.ExcluirUsuario);

        if (usuario == null)
            return NotFound();

        model.IdUsuario = usuario.IdUsuario;
        model.Tipo = usuario.Tipo;
        model.DataCadastro = usuario.DataCadastro;

        if (!ModelState.IsValid)
            return View(model);

        bool emailExiste = await _context.Usuario
            .AnyAsync(u => u.Email == model.Email.Trim() && u.IdUsuario != id);

        if (emailExiste)
        {
            ViewBag.Erro = "Este e-mail já está cadastrado para outro usuário.";
            return View(model);
        }

        bool inativar = model.Status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(model.MotivoInativacao) || model.PrazoInativacao == null))
        {
            ViewBag.Erro = "Ao inativar uma conta, o Motivo e o Prazo de Inativação são obrigatórios.";
            return View(model);
        }

        usuario.Nome = model.Nome.Trim();
        usuario.Email = model.Email.Trim();
        usuario.InativarUsuario = inativar;
        usuario.MotivoInativacao = inativar ? model.MotivoInativacao?.Trim() : null;
        usuario.PrazoInativacao = inativar ? model.PrazoInativacao : null;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Alterações do usuário salvas com sucesso!";
        return RedirectToAction(nameof(Editar), new { id = usuario.IdUsuario });
    }

    // POST: /Usuario/Excluir/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        usuario.ExcluirUsuario = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Conta marcada como excluída com sucesso.";
        return RedirectToAction(nameof(Listar));
    }
}