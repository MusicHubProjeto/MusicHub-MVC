using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers;

public class UsuariosController : Controller
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Usuarios
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var primeiroUsuario = await _context.Usuario
            .Where(u => !u.ExcluirUsuario)
            .OrderBy(u => u.IdUsuario)
            .FirstOrDefaultAsync();

        if (primeiroUsuario == null)
            return NotFound("Nenhum usuário ativo encontrado no banco de dados.");

        return RedirectToAction(nameof(Editar), new { id = primeiroUsuario.IdUsuario });
    }

    // GET: /Usuarios/Editar/1
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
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

    // POST: /Usuarios/Editar/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EditarUsuarioViewModel model)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !u.ExcluirUsuario);

        if (usuario == null)
            return NotFound();

        model.IdUsuario = usuario.IdUsuario;
        model.Tipo = usuario.Tipo;
        model.DataCadastro = usuario.DataCadastro;

        if (!ModelState.IsValid)
            return View(model);

        // Verifica duplicidade de e-mail em outro usuário (UQ_Usuario_Email)
        bool emailExiste = await _context.Usuario
            .AnyAsync(u => u.Email == model.Email.Trim() && u.IdUsuario != id);

        if (emailExiste)
        {
            ViewBag.Erro = "Este e-mail já está cadastrado para outro usuário.";
            return View(model);
        }

        // Regra CHECK CK_Usuario_Inativacao do DDL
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

    // POST: /Usuarios/Excluir/1 (Exclusão lógica conforme regra Excluir_Usuario do DDL)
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
        return RedirectToAction(nameof(Index));
    }
}