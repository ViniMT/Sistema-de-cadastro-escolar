using EM.Repository.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// register AlunoRepository as scoped with a SQLite file in App_Data
var dbPath = System.IO.Path.Combine(builder.Environment.ContentRootPath, "App_Data");
System.IO.Directory.CreateDirectory(dbPath);
var dbFile = System.IO.Path.Combine(dbPath, "alunos.db");
var connectionString = $"Data Source={dbFile}";

builder.Services.AddScoped(sp => new AlunoRepository(connectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Aluno}/{action=Index}/{id?}");

app.Run();
