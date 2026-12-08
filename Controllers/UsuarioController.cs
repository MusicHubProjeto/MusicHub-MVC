using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    public UsuarioController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var primeiroUsuario = await _context.Usuario.OrderBy(u => u.IdUsuario).FirstOrDefaultAsync();
        if (primeiroUsuario == null)
            return NotFound("Nenhum usuário cadastrado no banco de dados.");

        return RedirectToAction(nameof(Editar), new { id = primeiroUsuario.IdUsuario });
    }

    // GET: /Usuarios/Editar/5
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        return View(usuario);
    }

    // POST: /Usuarios/Editar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        int id,
        string nome,
        string email,
        string status,
        string? motivoInativacao,
        string? prazoInativacao)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
        {
            ViewBag.Erro = "Nome completo e e-mail são obrigatórios.";
            return View(usuario);
        }

        // Regra CHECK de inativação
        bool inativar = status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(motivoInativacao) || string.IsNullOrWhiteSpace(prazoInativacao)))
        {
            ViewBag.Erro = "Ao inativar um usuário, o Motivo e o Prazo de Inativação são obrigatórios.";
            usuario.InativarUsuario = true;
            return View(usuario);
        }

        usuario.Nome = nome.Trim();
        usuario.Email = email.Trim();
        usuario.InativarUsuario = inativar;
        usuario.MotivoInativacao = inativar ? motivoInativacao?.Trim() : null;
        // usuario.PrazoInativacao = inativar ? prazoInativacao?.Trim() : null;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Alterações do usuário salvas com sucesso!";
        return RedirectToAction(nameof(Editar), new { id = usuario.IdUsuario });
    }

    // POST: /Usuarios/Excluir/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        _context.Usuario.Remove(usuario);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário excluído permanentemente.";
        return RedirectToAction(nameof(Index));
    }
}