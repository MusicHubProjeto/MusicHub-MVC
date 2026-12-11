
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers
{
  
    public class LoginCadastroController : Controller
    {
        
        private readonly AppDbContext _context;
        private readonly ILogger<LoginCadastroController> _logger;
        private readonly IPasswordHasher<Usuario> _hasher;

        public LoginCadastroController(AppDbContext context, ILogger<LoginCadastroController> logger, IPasswordHasher<Usuario> hasher)
        {
            _context = context;
            _logger = logger;
            _hasher = hasher;

        }

        [HttpGet]
        public IActionResult Index(string painel = "login")
        {
            
            ViewBag.Painel = painel;
            return View(new LoginCadastroViewModels());
        }

        [HttpPost]
        public async Task<IActionResult>Logar(LoginViewModels login)
        {
            
            if(!ModelState.IsValid)
            {
                return View("Index", new LoginCadastroViewModels{Login = login});
            }

            var email = login.Email.Trim().ToLowerInvariant();

            try
            {
                var usuario = await _context.Usuario.FirstOrDefaultAsync(a => a.Email == email);
                
                if(usuario == null || _hasher.VerifyHashedPassword(usuario, usuario.Senha, login.Senha) == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError("Login.Senha","E-mail ou senha incorretos.");
                    return View("Index", new LoginCadastroViewModels{Login = login});
                }

                if(usuario.ExcluirUsuario == true || usuario.InativarUsuario == true)
                {
                    ModelState.AddModelError("Login.Senha","Esta conta está inativa.");
                    return View("Index", new LoginCadastroViewModels{Login = login});
                }

                var admin = await _context.Administrador.AnyAsync(a => a.IdAdministrador == usuario.IdUsuario);

                var role = admin ? "Administrador" : "Ouvinte";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, role),
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                if (admin)
                    return RedirectToAction("Index", "Admin");

                    return RedirectToAction("Index", "Home");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erro ao fazer login");
                ModelState.AddModelError(string.Empty, "Não foi possivel acessar o banco de dados.");
                return View("Index", new LoginCadastroViewModels{Login = login}); 
            }
            
            

          
        }
       
        [HttpPost]
         public async Task<IActionResult>Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Cadastro(CadastroViewModels cadastro)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.Painel = "cadastro";
                return View("Index", new LoginCadastroViewModels{Cadastro = cadastro});
            }

            var email = cadastro.Email.Trim().ToLowerInvariant();

            try
            {
                var existe =await _context.Usuario.AnyAsync(a => a.Email == email);

                if(existe)
                {
                    ModelState.AddModelError("Cadastro.Email", "Este e-mail já está cadastrado.");
                    ViewBag.Painel = "cadastro";
                    return View("Index", new LoginCadastroViewModels { Cadastro = cadastro });
                }
                 
                var usuario = new Usuario
                {
                    Nome = cadastro.Nome.Trim(),
                    Email = email,
                    Tipo = "O",          // Ouvinte: exigido pelo banco (CK_Usuario_Tipo)
                };

                usuario.UsuarioOuvinte.Add(new UsuarioOuvinte { Tipo = "O" });

                usuario.Senha = _hasher.HashPassword(usuario, cadastro.Senha);

                _context.Usuario.Add(usuario);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar Usuario");
                ModelState.AddModelError(string.Empty, "Não foi possível concluir o cadastro.");
                ViewBag.Painel = "cadastro";
                return View("Index", new LoginCadastroViewModels { Cadastro = cadastro });
            }

                TempData["Mensagem"] = "Conta criada! Entre com seu e-mail e senha.";
                return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return Content("Você não tem permissão para acessar esta página.");
        }
    }
}

