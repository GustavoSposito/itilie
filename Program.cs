using Microsoft.EntityFrameworkCore;
using Museu_ITILIE.Context;
using Museu_ITILIE.Interfaces;
using Museu_ITILIE.Repositories;
using Museu_ITILIE.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados
builder.Services.AddDbContext<ItilieContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registro de Repositórios e Services
builder.Services.AddScoped<IObraRepository, ObraRepository>();
builder.Services.AddScoped<ObraService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IArtistaRepository, ArtistaRepository>();
builder.Services.AddScoped<AutenticacaoService>();

// ADIÇÃO: Configuração de Sessão
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Define que a sessão expira em 30 min
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Ativa o suporte para MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Galeria/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ADIÇÃO: Ativa o uso de Sessão no pipeline da aplicação
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Galeria}/{action=Index}/{id?}");

app.Run();