using Microsoft.EntityFrameworkCore;
using SistemaRifa.Data;
using SistemaRifa.Data.Repositories;
using SistemaRifa.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ReservaRepository>();
builder.Services.AddScoped<ConfiguracionRepository>();
builder.Services.AddScoped<MedioPagoRepository>();
builder.Services.AddScoped<PagoRepository>();
builder.Services.AddScoped<MensajeWhatsappRepository>();
builder.Services.AddScoped<GanadorRepository>();
builder.Services.AddScoped<ConfiguracionPagoRepository>();

// Servicios
// Servicios
builder.Services.AddScoped<ConfiguracionService>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<ReporteService>();
builder.Services.AddSingleton<NumeroService>();

// =======================
// SESIONES
// =======================

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();