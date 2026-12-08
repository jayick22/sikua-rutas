using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using SikuaRutas.Api.Infraestructura.Persistencia;
using SikuaRutas.Api.Modulos.Comunidades.Controllers;
using SikuaRutas.Api.Modulos.Comunidades.Contratos;

namespace SikuaRutas.IntegrationTests;

public sealed class ComunidadesHttpTests
{
    [Fact]
    public async Task Post_Valido_Devuelve201YPersisteSinAutenticacion()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "  Comunidad HTTP  ", observaciones = "   " });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var contenido = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(contenido);
        Assert.True(contenido.IdComunidad > 0);
        Assert.Equal("Comunidad HTTP", contenido.Nombre);
        Assert.True(contenido.Activa);
        Assert.Null(contenido.Observaciones);
        await using var db = escenario.CrearContexto();
        var guardada = await db.Comunidades.SingleAsync(c => c.IdComunidad == contenido.IdComunidad);
        Assert.Equal(contenido.Nombre, guardada.Nombre);
        Assert.True(guardada.Activa);
        Assert.Null(guardada.Ubicacion);
        Assert.Equal(guardada.FechaCreacion, guardada.FechaActualizacion);
    }

    [Fact]
    public async Task Post_ConUbicacion_DevuelveYPersisteLongitudLatitudConSrid4326()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Comunidad georreferenciada", longitud = -83.4567, latitud = 9.8765 });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var contenido = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(contenido);
        Assert.Equal(-83.4567, contenido.Longitud);
        Assert.Equal(9.8765, contenido.Latitud);
        await using var db = escenario.CrearContexto();
        var guardada = await db.Comunidades.SingleAsync(c => c.IdComunidad == contenido.IdComunidad);
        Assert.NotNull(guardada.Ubicacion);
        Assert.Equal(-83.4567, guardada.Ubicacion.X, 4);
        Assert.Equal(9.8765, guardada.Ubicacion.Y, 4);
        Assert.Equal(4326, guardada.Ubicacion.SRID);
    }

    [Theory]
    [InlineData("{\"longitud\":-83.4}")]
    [InlineData("{\"latitud\":9.8}")]
    [InlineData("{\"longitud\":-181,\"latitud\":9.8}")]
    [InlineData("{\"longitud\":-83.4,\"latitud\":91}")]
    public async Task Post_CoordenadasInvalidas_Devuelve400SinInsertar(string coordenadas)
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        await using var db = escenario.CrearContexto();
        var cantidad = await db.Comunidades.CountAsync();
        var solicitud = "{\"nombre\":\"Coordenada inválida\"," + coordenadas.TrimStart('{');
        using var respuesta = await escenario.Cliente.PostAsync("/api/comunidades", new StringContent(solicitud, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal(cantidad, await db.Comunidades.CountAsync());
    }

    [Fact]
    public async Task Put_CambiaOUnaUbicacionYPermiteLimpiarla()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var creada = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Comunidad a ubicar", longitud = -83.4, latitud = 9.8 });
        var original = await creada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(original);
        using var actualizada = await escenario.Cliente.PutAsJsonAsync($"/api/comunidades/{original.IdComunidad}", new { nombre = "Comunidad ubicada", longitud = 180, latitud = -90 });
        Assert.Equal(HttpStatusCode.OK, actualizada.StatusCode);
        var contenido = await actualizada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(contenido);
        Assert.Equal(180, contenido.Longitud);
        Assert.Equal(-90, contenido.Latitud);
        using var limpiada = await escenario.Cliente.PutAsJsonAsync($"/api/comunidades/{original.IdComunidad}", new { nombre = "Comunidad sin ubicación" });
        Assert.Equal(HttpStatusCode.OK, limpiada.StatusCode);
        var sinUbicacion = await limpiada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(sinUbicacion);
        Assert.Null(sinUbicacion.Longitud);
        Assert.Null(sinUbicacion.Latitud);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"nombre\":null}")]
    [InlineData("{\"nombre\":\"\"}")]
    [InlineData("{\"nombre\":\"   \"}")]
    [InlineData("{\"nombre\":123}")]
    [InlineData("{json inválido")]
    [InlineData("null")]
    [InlineData("")]
    public async Task Post_Invalido_Devuelve400SinInsertar(string json)
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        await using var db = escenario.CrearContexto();
        var cantidad = await db.Comunidades.CountAsync();
        using var cuerpo = new StringContent(json, Encoding.UTF8, "application/json");
        using var respuesta = await escenario.Cliente.PostAsync("/api/comunidades", cuerpo);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problema);
        Assert.Equal(400, problema.Status);
        Assert.NotEmpty(problema.Errors);
        Assert.Equal(cantidad, await db.Comunidades.CountAsync());
    }

    [Fact]
    public async Task Get_PorIdExistente_Devuelve200YComunidad()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var creada = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Comunidad para consulta", nombreAlternativo = "Alternativo" });
        Assert.Equal(HttpStatusCode.Created, creada.StatusCode);
        var registro = await creada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(registro);
        using var respuesta = await escenario.Cliente.GetAsync($"/api/comunidades/{registro.IdComunidad}");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var consultada = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(consultada);
        Assert.Equal(registro.IdComunidad, consultada.IdComunidad);
        Assert.Equal("Comunidad para consulta", consultada.Nombre);
        Assert.Equal("Alternativo", consultada.NombreAlternativo);
    }

    [Fact]
    public async Task Get_PorIdInexistente_Devuelve404()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.GetAsync("/api/comunidades/2147483647");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Post_Valido_DevuelveLocationConsultable()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Comunidad con Location" });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);
        using var consulta = await escenario.Cliente.GetAsync(respuesta.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);
    }
    [Fact]
    public async Task Get_Listar_DevuelveActivasEInactivasOrdenadasPorNombre()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var zeta = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Zeta para listado" });
        using var alfa = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Alfa para listado" });
        Assert.Equal(HttpStatusCode.Created, zeta.StatusCode);
        Assert.Equal(HttpStatusCode.Created, alfa.StatusCode);
        var zetaCreada = await zeta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(zetaCreada);

        using var desactivada = await escenario.Cliente.DeleteAsync($"/api/comunidades/{zetaCreada.IdComunidad}");
        Assert.Equal(HttpStatusCode.NoContent, desactivada.StatusCode);
        using var respuesta = await escenario.Cliente.GetAsync("/api/comunidades");
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var comunidades = await respuesta.Content.ReadFromJsonAsync<List<ComunidadRespuesta>>();
        Assert.NotNull(comunidades);
        var zetaLista = Assert.Single(comunidades, c => c.IdComunidad == zetaCreada.IdComunidad);
        Assert.False(zetaLista.Activa);
        Assert.Equal(comunidades.OrderBy(c => c.Nombre).Select(c => c.IdComunidad), comunidades.Select(c => c.IdComunidad));
    }

    [Fact]
    public async Task Put_Valido_ActualizaDatosNormalizadosYConservaEstadoActivo()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var creada = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Original para edición" });
        var original = await creada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(original);
        using var respuesta = await escenario.Cliente.PutAsJsonAsync($"/api/comunidades/{original.IdComunidad}", new { nombre = "  Nombre actualizado  ", nombreAlternativo = "  Alternativo  ", descripcion = "  Descripción  ", observaciones = "   " });
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var editada = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(editada);
        Assert.Equal(original.IdComunidad, editada.IdComunidad);
        Assert.Equal("Nombre actualizado", editada.Nombre);
        Assert.Equal("Alternativo", editada.NombreAlternativo);
        Assert.Equal("Descripción", editada.Descripcion);
        Assert.Null(editada.Observaciones);
        Assert.True(editada.Activa);
        Assert.InRange(Math.Abs((original.FechaCreacion - editada.FechaCreacion).Ticks), 0, 10);
        Assert.True(editada.FechaActualizacion >= original.FechaActualizacion);
    }

    [Fact]
    public async Task Put_Invalido_Devuelve400YSinCambios()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var creada = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Original intacto" });
        var original = await creada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(original);
        using var respuesta = await escenario.Cliente.PutAsJsonAsync($"/api/comunidades/{original.IdComunidad}", new { nombre = "   " });
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        using var consulta = await escenario.Cliente.GetAsync($"/api/comunidades/{original.IdComunidad}");
        var conservada = await consulta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(conservada);
        Assert.Equal("Original intacto", conservada.Nombre);
    }

    [Fact]
    public async Task Put_Inexistente_Devuelve404()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.PutAsJsonAsync("/api/comunidades/2147483647", new { nombre = "Comunidad nueva" });
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Delete_Existente_DesactivaSinEliminarYEsIdempotente()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var creada = await escenario.Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = "Comunidad para desactivar" });
        var original = await creada.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(original);
        using var primera = await escenario.Cliente.DeleteAsync($"/api/comunidades/{original.IdComunidad}");
        Assert.Equal(HttpStatusCode.NoContent, primera.StatusCode);
        using var segunda = await escenario.Cliente.DeleteAsync($"/api/comunidades/{original.IdComunidad}");
        Assert.Equal(HttpStatusCode.NoContent, segunda.StatusCode);
        using var consulta = await escenario.Cliente.GetAsync($"/api/comunidades/{original.IdComunidad}");
        Assert.Equal(HttpStatusCode.OK, consulta.StatusCode);
        var desactivada = await consulta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
        Assert.NotNull(desactivada);
        Assert.False(desactivada.Activa);
        Assert.Equal(original.Nombre, desactivada.Nombre);
        Assert.True(desactivada.FechaActualizacion >= original.FechaActualizacion);
    }

    [Fact]
    public async Task Delete_Inexistente_Devuelve404()
    {
        await using var escenario = await EscenarioHttp.CrearAsync();
        using var respuesta = await escenario.Cliente.DeleteAsync("/api/comunidades/2147483647");
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }
    private sealed class EscenarioHttp : IAsyncDisposable
    {
        private readonly NpgsqlDataSource fuente;
        private readonly NpgsqlConnection conexion;
        private readonly NpgsqlTransaction transaccion;
        private readonly WebApplicationFactory<ComunidadesController> fabrica;
        public HttpClient Cliente { get; }

        private EscenarioHttp(NpgsqlDataSource fuente, NpgsqlConnection conexion, NpgsqlTransaction transaccion)
        {
            this.fuente = fuente;
            this.conexion = conexion;
            this.transaccion = transaccion;
            fabrica = new WebApplicationFactory<ComunidadesController>().WithWebHostBuilder(host =>
            {
                host.UseEnvironment("Development");
                host.ConfigureServices(servicios =>
                {
                    servicios.RemoveAll<SikuaRutasDbContext>();
                    servicios.AddScoped(_ => CrearContexto());
                });
            });
            Cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        }

        public static async Task<EscenarioHttp> CrearAsync()
        {
            var configuracion = new ConfigurationBuilder().AddUserSecrets<SikuaRutasDbContext>().Build();
            var cadena = configuracion.GetConnectionString("SikuaRutas") ?? throw new InvalidOperationException("Falta la conexión SikuaRutas en User Secrets.");
            var datos = new NpgsqlConnectionStringBuilder(cadena);
            if (datos.Database != "sikua_rutas_dev" || (datos.Host != "localhost" && datos.Host != "127.0.0.1"))
                throw new InvalidOperationException("Las pruebas requieren sikua_rutas_dev en localhost.");
            var configurador = new NpgsqlDataSourceBuilder(cadena);
            configurador.UseNetTopologySuite();
            var fuente = configurador.Build();
            var conexion = fuente.CreateConnection();
            NpgsqlTransaction? transaccion = null;
            try
            {
                await conexion.OpenAsync();
                transaccion = await conexion.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
                return new EscenarioHttp(fuente, conexion, transaccion);
            }
            catch
            {
                if (transaccion is not null) await transaccion.DisposeAsync();
                await conexion.DisposeAsync(); await fuente.DisposeAsync();
                throw;
            }
        }

        public SikuaRutasDbContext CrearContexto()
        {
            var opciones = new DbContextOptionsBuilder<SikuaRutasDbContext>().UseNpgsql(conexion, postgres => postgres.UseNetTopologySuite()).Options;
            var db = new SikuaRutasDbContext(opciones);
            db.Database.UseTransaction(transaccion);
            return db;
        }

        public async ValueTask DisposeAsync()
        {
            try { Cliente.Dispose(); await fabrica.DisposeAsync(); }
            finally { try { await transaccion.DisposeAsync(); } finally { await conexion.DisposeAsync(); await fuente.DisposeAsync(); } }
        }
    }
}




