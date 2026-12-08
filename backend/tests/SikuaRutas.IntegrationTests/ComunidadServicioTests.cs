using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Comunidades.Contratos;
using SikuaRutas.Api.Modulos.Comunidades.Servicios;

namespace SikuaRutas.IntegrationTests;

public sealed class ComunidadServicioTests
{
    private static SikuaRutasDbContext CrearContexto()
    {
        var configuracion = new ConfigurationBuilder().AddUserSecrets<SikuaRutasDbContext>().Build();
        var conexion = configuracion.GetConnectionString("SikuaRutas") ?? throw new InvalidOperationException("Falta la conexión SikuaRutas en User Secrets de la API.");
        var datos = new NpgsqlConnectionStringBuilder(conexion);
        if (datos.Database != "sikua_rutas_dev" || (datos.Host != "localhost" && datos.Host != "127.0.0.1"))
            throw new InvalidOperationException("Estas pruebas requieren la base local sikua_rutas_dev.");
        var opciones = new DbContextOptionsBuilder<SikuaRutasDbContext>().UseNpgsql(conexion, postgres => postgres.UseNetTopologySuite()).Options;
        return new SikuaRutasDbContext(opciones);
    }

    [Fact]
    public async Task CrearAsync_GuardaComunidadActivaSinUbicacion()
    {
        await using var db = CrearContexto();
        await using var transaccion = await db.Database.BeginTransactionAsync();
        var servicio = new ComunidadServicio(db);
        var respuesta = await servicio.CrearAsync(new CrearComunidadSolicitud("  Comunidad de prueba  ", "  Alternativo  ", "  Descripción  ", "  Observaciones  "));
        Assert.True(respuesta.IdComunidad > 0);
        Assert.Equal("Comunidad de prueba", respuesta.Nombre);
        Assert.True(respuesta.Activa);
        db.ChangeTracker.Clear();
        var guardada = await db.Comunidades.SingleAsync(c => c.IdComunidad == respuesta.IdComunidad);
        Assert.Equal(respuesta.Nombre, guardada.Nombre);
        Assert.Equal("Alternativo", guardada.NombreAlternativo);
        Assert.Equal("Descripción", guardada.Descripcion);
        Assert.Equal("Observaciones", guardada.Observaciones);
        Assert.True(guardada.Activa);
        Assert.Null(guardada.Ubicacion);
        Assert.NotEqual(default(DateTime), guardada.FechaCreacion);
        Assert.Equal(guardada.FechaCreacion, guardada.FechaActualizacion);
        Assert.Equal(DateTimeKind.Utc, guardada.FechaCreacion.Kind);
        await transaccion.RollbackAsync();
        await using var verificacion = CrearContexto();
        Assert.False(await verificacion.Comunidades.AnyAsync(c => c.IdComunidad == respuesta.IdComunidad));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CrearAsync_GuardaOpcionalesVaciosComoNull(string? valor)
    {
        await using var db = CrearContexto();
        await using var transaccion = await db.Database.BeginTransactionAsync();
        var servicio = new ComunidadServicio(db);
        var respuesta = await servicio.CrearAsync(new CrearComunidadSolicitud("Comunidad de prueba", valor, valor, valor));
        db.ChangeTracker.Clear();
        var guardada = await db.Comunidades.SingleAsync(c => c.IdComunidad == respuesta.IdComunidad);
        Assert.Null(guardada.NombreAlternativo);
        Assert.Null(guardada.Descripcion);
        Assert.Null(guardada.Observaciones);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task CrearAsync_RechazaNombreVacioSinGuardar(string? nombre)
    {
        await using var db = CrearContexto();
        await using var transaccion = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var servicio = new ComunidadServicio(db);
        var cantidadInicial = await db.Comunidades.CountAsync();
        await Assert.ThrowsAsync<ValidationException>(() => servicio.CrearAsync(new CrearComunidadSolicitud(nombre!)));
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Equal(cantidadInicial, await db.Comunidades.CountAsync());
    }
}
