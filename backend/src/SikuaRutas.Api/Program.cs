using Microsoft.EntityFrameworkCore;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Comunidades.Servicios;
using SikuaRutas.Api.Modulos.Segmentos.Servicios;
using SikuaRutas.Api.Modulos.Segmentos.Configuracion;
using SikuaRutas.Api.Modulos.Rutas.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddScoped<ComunidadServicio>();
builder.Services.AddScoped<SegmentoServicio>();
builder.Services.AddScoped<RutaServicio>();
builder.Services.Configure<ValoresControladosSegmento>(builder.Configuration.GetSection("ValoresControlados:Segmentos"));



var connectionString =
    builder.Configuration.GetConnectionString("SikuaRutas")
    ?? throw new InvalidOperationException(
        "Falta configurar ConnectionStrings:SikuaRutas.");

builder.Services.AddDbContext<SikuaRutasDbContext>(options =>
    options.UseNpgsql(
        connectionString,
        postgres => postgres.UseNetTopologySuite()));
var app = builder.Build();

if (app.Environment.IsDevelopment()
    && builder.Configuration.GetValue<bool>("VerificarBaseDeDatos"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var db = scope.ServiceProvider
        .GetRequiredService<SikuaRutasDbContext>();

    await db.Database.OpenConnectionAsync();
    await db.Database.CloseConnectionAsync();

    app.Logger.LogInformation(
        "Conexión con PostgreSQL verificada correctamente.");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
