using Microsoft.EntityFrameworkCore;
using PdfBundleApp.Infrastructure.Data;
using PdfBundleApp.Services;
using PdfBundleApp.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBundleService, BundleService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IConverterService, ConverterService>();
var app = builder.Build();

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
    // "Bundle" o'rniga "Converter" deb yozamiz
    pattern: "{controller=Converter}/{action=Index}/{id?}");

app.Run();
