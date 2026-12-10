using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;
using System.Security.Cryptography;

namespace MusicHubMVC.Controllers;

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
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

    // GET: /Usuario/Criar
    [HttpGet]
    public async Task<IActionResult> Criar()
    {
        await CarregarPerfilAdminAsync();
        return View();
    }

    // POST: /Usuario/Criar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        string? nome,
        string? email,
        string? tipo,
        string? status,
        string? motivoInativacao,
        DateOnly? prazoInativacao)
    {
        await CarregarPerfilAdminAsync();

        nome = nome?.Trim() ?? "";
        email = email?.Trim() ?? "";
        tipo = string.IsNullOrWhiteSpace(tipo) ? "O" : tipo;
        status = status == "inativo" ? "inativo" : "ativo";
        motivoInativacao = motivoInativacao?.Trim();

        // Devolve o formulário preenchido quando algo dá errado
        IActionResult Reexibir(string? erro = null, string? erroEmail = null)
        {
            ViewBag.Nome = nome;
            ViewBag.Email = email;
            ViewBag.Tipo = tipo;
            ViewBag.Status = status;
            ViewBag.MotivoInativacao = motivoInativacao;
            ViewBag.PrazoInativacao = prazoInativacao?.ToString("yyyy-MM-dd");
            ViewBag.Erro = erro;
            ViewBag.ErroEmail = erroEmail;
            return View();
        }

        if (nome.Length == 0)
            return Reexibir("O nome completo é obrigatório.");

        if (nome.Length > 100)
            return Reexibir("O nome deve ter no máximo 100 caracteres.");

        if (email.Length == 0)
            return Reexibir("O e-mail é obrigatório.");

        if (email.Length > 100 || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            return Reexibir(erroEmail: "Informe um e-mail válido.");

        // CK_Usuario_Tipo: só 'O' (Ouvinte) ou 'A' (Administrador)
        if (tipo != "O" && tipo != "A")
            return Reexibir("Selecione um tipo de perfil válido.");

        // UQ_Usuario_Email
        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == email);
        if (emailExiste)
            return Reexibir(erroEmail: "Este e-mail já está cadastrado para outro usuário.");

        // CK_Usuario_Inativacao
        bool inativar = status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(motivoInativacao) || prazoInativacao == null))
            return Reexibir("Ao cadastrar um usuário como Inativo, o Motivo e o Prazo de Inativação são obrigatórios.");

        var usuario = new Usuario
        {
            Nome = nome,
            Email = email,
            Tipo = tipo,
            DataCadastro = DateTime.Now,
            ExcluirUsuario = false,
            InativarUsuario = inativar,
            MotivoInativacao = inativar ? motivoInativacao : null,
            PrazoInativacao = inativar ? prazoInativacao : null,
            Senha = string.Empty
        };

        // Senha é NOT NULL (hash). O usuário define a dela pelo convite, então salvamos
        // o hash de uma senha temporária aleatória.
        usuario.Senha = _passwordHasher.HashPassword(usuario, GerarSenhaTemporaria());

        await using var transacao = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync(); // gera o IdUsuario

            if (usuario.Tipo == "A")
                _context.Administrador.Add(new Administrador { IdAdministrador = usuario.IdUsuario, Tipo = "A" });
            else
                _context.UsuarioOuvinte.Add(new UsuarioOuvinte { IdUsuarioOuvinte = usuario.IdUsuario, Tipo = "O" });

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transacao.RollbackAsync();
            return Reexibir("Não foi possível cadastrar o usuário. Verifique os dados e tente novamente.");
        }

        // TODO: enviar o convite por e-mail quando existir o serviço de e-mail.

        TempData["Sucesso"] = $"Usuário \"{usuario.Nome}\" cadastrado com sucesso!";
        return RedirectToAction(nameof(Listar));
    }

    private static string GerarSenhaTemporaria()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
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