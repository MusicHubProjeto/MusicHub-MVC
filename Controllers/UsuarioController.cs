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


    // GET: /Usuario -> Redireciona para a listagem de usuários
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
        // Quantidade de usuários por página
        int pageSize = 20;


        // Consulta inicial no banco (ignorando excluídos logicamente)
        var consulta = _context.Usuario
            .AsNoTracking()
            .Where(u => !u.ExcluirUsuario);


        // Métricas gerais
        ViewBag.Total = await consulta.CountAsync();


        ViewBag.Ativos = await consulta
            .CountAsync(u => !u.InativarUsuario);


        ViewBag.Inativos = await consulta
            .CountAsync(u => u.InativarUsuario);


        // Pesquisa por nome ou e-mail
        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();


            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca));
        }


        // Filtro por status
        if (status == "ativos")
        {
            consulta = consulta.Where(u => !u.InativarUsuario);
        }
        else if (status == "inativos")
        {
            consulta = consulta.Where(u => u.InativarUsuario);
        }


        // Conta os resultados após pesquisa e filtro
        int totalFiltrado = await consulta.CountAsync();


        // Calcula a quantidade de páginas
        int totalPaginas = (int)Math.Ceiling(totalFiltrado / (double)pageSize);


        // Garante pelo menos uma página
        if (totalPaginas == 0)
        {
            totalPaginas = 1;
        }


        // Verifica se a página solicitada é válida
        if (page < 1)
        {
            page = 1;
        }
        else if (page > totalPaginas)
        {
            page = totalPaginas;
        }


        // Envia informações para a View
        ViewBag.Busca = busca;
        ViewBag.Status = status ?? "todos";
        ViewBag.TotalFiltrado = totalFiltrado;
        ViewBag.PaginaAtual = page;
        ViewBag.TotalPaginas = totalPaginas;


        // Busca somente os usuários da página atual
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


    // POST: /Usuario/Excluir/1 (Exclusão lógica conforme regra Excluir_Usuario do DDL)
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