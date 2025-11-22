using Pomelo.EntityFrameworkCore.MySql;
using FacturasWeb.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var conn = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(conn))
{
    Console.WriteLine("DEBUG: DefaultConnection está vacío");
}
else
{
    var masked = System.Text.RegularExpressions.Regex.Replace(conn, @"(password=)[^;]+", "$1***", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    Console.WriteLine("DEBUG: DefaultConnection = " + masked);
}

try
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(conn, ServerVersion.AutoDetect(conn)));
}
catch
{
    var fallback = new MySqlServerVersion(new Version(8, 0, 32));
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(conn, fallback));
}

builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Añade esto temporalmente antes de app.MapControllerRoute(...)
app.MapGet("/check-db", async (IServiceProvider sp) =>
{
    using var scope = sp.CreateScope();
    var ctx = scope.ServiceProvider.GetService<AppDbContext>();
    if (ctx == null) return Results.Text("DI: AppDbContext NO resuelto");
    try { var c = await ctx.Empleados.CountAsync(); return Results.Text($"OK: Empleados={c}"); }
    catch (Exception ex) { return Results.Text("ERROR DB: " + ex.Message); }
});

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();