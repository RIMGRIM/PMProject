using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;                      
using PMProject.Data;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Options;
using PMProject.Infrastructure.Finish;

var builder = WebApplication.CreateBuilder(args);

ExcelPackage.License.SetNonCommercialPersonal("Doong");

builder.Services.AddDbContext<PMDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<FinishDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<FinishImportService>();

var importSection = builder.Configuration.GetSection("Importing");
var importOptions = new ImportOptions();
importSection.Bind(importOptions);
builder.Services.AddSingleton(importOptions);

var importerTypes = typeof(IExcelImporter).Assembly
    .GetTypes()
    .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IExcelImporter).IsAssignableFrom(t));
foreach (var t in importerTypes)
    builder.Services.AddTransient(typeof(IExcelImporter), t);

builder.Services.AddScoped<TemplateResolver>();
builder.Services.AddScoped<ImportService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Upload}/{action=Index}/{id?}");

app.Run();
