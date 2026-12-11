using EjemploWeb4_BBDD_Cifrado.Servicios;
using EjemploWeb4_BBDD_Cifrado.Models;
using EjemploWeb4_BBDD_Cifrado.Interfaces;
using EjemploWeb4_BBDD_Cifrado.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ****** AÑADIDO POR MI
builder.Services.AddDbContext<UsuariosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sqlUsuarios")));

builder.Services.AddTransient<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddTransient<IRepositorioUsu,RepositorioUsuarios>();

// ****** FIN AÑADIDO POR MI


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
