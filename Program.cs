using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

var caminhoEnv = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if(File.Exists(caminhoEnv))
{
    Env.Load(caminhoEnv);
}

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//*Configura a autenticação utilizando cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Configurações do cookie de autenticação
        options.LoginPath = "/LoginCadastro/Index"; // Página de login caso n esteja autenticado
        options.AccessDeniedPath = "/LoginCadastro/AcessoNegado"; // Página de acesso negado caso nao tenha permissão

        options.ExpireTimeSpan = TimeSpan.FromHours(2); // Tempo de expiração do cookie

        options.SlidingExpiration = true; // Atualiza o tempo de expiração a cada requisição
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

