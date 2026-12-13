using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    )
);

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

using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

        const string emailAdmin = "admin@musichub.com";

        if (!db.Usuario.Any(u => u.Email == emailAdmin))
        {
            var admin = new Usuario { Nome = "Admin", Email = emailAdmin, Tipo = "A" };
            admin.Senha = hasher.HashPassword(admin, "Admin@123");

            db.Usuario.Add(admin);
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Não foi possível criar o admin inicial.");
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

