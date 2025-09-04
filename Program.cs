using Microsoft.EntityFrameworkCore;
using PMProject.Data;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Options;


var builder = WebApplication.CreateBuilder(args);


// DbContext（自行改為實際連線字串）
builder.Services.AddDbContext<PMDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// 綁定 ImportOptions
var importSection = builder.Configuration.GetSection("Importing");
var importOptions = new ImportOptions();
importSection.Bind(importOptions);
builder.Services.AddSingleton(importOptions);


// 掃描並註冊所有 IExcelImporter（反射）
var importerTypes = typeof(IExcelImporter).Assembly
.GetTypes()
.Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IExcelImporter).IsAssignableFrom(t));
foreach (var t in importerTypes)
builder.Services.AddTransient(typeof(IExcelImporter), t);


// 核心服務
builder.Services.AddScoped<TemplateResolver>();
builder.Services.AddScoped<ImportService>();
builder.Services.AddControllersWithViews(); // 確保有 MVC

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Upload}/{action=Index}/{id?}"); // ← 預設到 Upload/Index

// ⚠️ 如果你的 Program.cs 內有這種 SPA 退回：請移除或註解掉
// app.MapFallbackToFile("index.html");

app.Run();
