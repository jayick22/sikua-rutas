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
using SikuaRutas.Api.Modulos.Comunidades.Contratos;
using SikuaRutas.Api.Modulos.Segmentos.Controllers;
using SikuaRutas.Api.Modulos.Segmentos.Contratos;

namespace SikuaRutas.IntegrationTests;

public sealed class SegmentosHttpTests
{
    [Fact]
    public async Task Post_Valido_PersisteDatosGeometriaYParCanonico()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var respuesta = await e.Cliente.PostAsJsonAsync("/api/segmentos", new { comunidadA = b, comunidadB = a, distanciaKm = 3.125, tipoCamino = " Sendero ", mediosTransporte = new[] { " A pie ", "Caballo", "a PIE" }, caracteristicas = new[] { " Puente " }, geometria = new { type = "LineString", coordinates = new[] { new[] { -83.4, 9.8 }, new[] { -83.3, 9.9 } } } });
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);
        var segmento = await respuesta.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(segmento);
        Assert.Equal(a, segmento.ComunidadA);
        Assert.Equal(b, segmento.ComunidadB);
        Assert.Equal(3.125m, segmento.DistanciaKm);
        Assert.Equal("Sendero", segmento.TipoCamino);
        Assert.Equal(new[] { "A pie", "Caballo" }, segmento.MediosTransporte);
        Assert.Equal("LineString", segmento.Geometria?.Type);
        Assert.Equal(2, segmento.Geometria?.Coordinates.Length);
        await using var db = e.CrearContexto();
        var persistido = await db.Segmentos.SingleAsync(s => s.IdSegmento == segmento.IdSegmento);
        Assert.Equal(4326, persistido.Geometria?.SRID);
        Assert.Equal(a, persistido.ComunidadAId);
        Assert.Equal(b, persistido.ComunidadBId);
    }

    [Theory]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":1,\"distanciaKm\":1,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[\"A pie\"]}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":0,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[\"A pie\"]}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\" \",\"mediosTransporte\":[\"A pie\"]}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[]}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[\" \"],\"geometria\":{\"type\":\"Point\",\"coordinates\":[1,2]}}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[\"A pie\"],\"geometria\":{\"type\":\"LineString\",\"coordinates\":[[200,2],[1,2]]}}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\"CaminoInventado\",\"mediosTransporte\":[\"A pie\"]}")]
    [InlineData("{\"comunidadA\":1,\"comunidadB\":2,\"distanciaKm\":1,\"tipoCamino\":\"Sendero\",\"mediosTransporte\":[\"Vehículo inventado\"]}")]
    public async Task Post_Invalido_Devuelve400(string json)
    {
        await using var e = await Escenario.CrearAsync();
        using var respuesta = await e.Cliente.PostAsync("/api/segmentos", new StringContent(json, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.NotNull(await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>());
    }

    [Fact]
    public async Task Post_ParInvertidoDuplicado_Devuelve400()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var primero = await e.CrearSegmentoAsync(a, b);
        Assert.Equal(HttpStatusCode.Created, primero.StatusCode);
        using var duplicado = await e.CrearSegmentoAsync(b, a);
        Assert.Equal(HttpStatusCode.BadRequest, duplicado.StatusCode);
    }

    [Fact]
    public async Task Post_ComunidadInactiva_Devuelve400()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var desactivada = await e.Cliente.DeleteAsync($"/api/comunidades/{b}");
        Assert.Equal(HttpStatusCode.NoContent, desactivada.StatusCode);
        using var respuesta = await e.CrearSegmentoAsync(a, b);
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Get_ListarYObtener_DevuelveSegmento()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var creada = await e.CrearSegmentoAsync(a, b);
        var nuevo = await creada.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(nuevo);
        using var individual = await e.Cliente.GetAsync($"/api/segmentos/{nuevo.IdSegmento}");
        Assert.Equal(HttpStatusCode.OK, individual.StatusCode);
        var respuesta = await individual.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(respuesta);
        Assert.Equal(nuevo.IdSegmento, respuesta.IdSegmento);
        using var listado = await e.Cliente.GetAsync("/api/segmentos");
        Assert.Equal(HttpStatusCode.OK, listado.StatusCode);
        var segmentos = await listado.Content.ReadFromJsonAsync<List<SegmentoRespuesta>>();
        Assert.NotNull(segmentos);
        Assert.Contains(segmentos, s => s.IdSegmento == nuevo.IdSegmento);
    }

    [Fact]
    public async Task Put_ActualizaYNormalizaCampos()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var creada = await e.CrearSegmentoAsync(a, b);
        var original = await creada.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(original);
        using var editada = await e.Cliente.PutAsJsonAsync($"/api/segmentos/{original.IdSegmento}", new { comunidadA = b, comunidadB = a, distanciaKm = 4.75, tipoCamino = "  Lastre  ", mediosTransporte = new[] { " 4x4 ", "Moto" }, dificultad = "  Alta ", condicionActual = "Regular", caracteristicas = new[] { " Cruce de río ", "Puente" }, observaciones = "  Nota  " });
        Assert.Equal(HttpStatusCode.OK, editada.StatusCode);
        var respuesta = await editada.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(respuesta);
        Assert.Equal(4.75m, respuesta.DistanciaKm);
        Assert.Equal("Lastre", respuesta.TipoCamino);
        Assert.Equal(new[] { "4x4", "Moto" }, respuesta.MediosTransporte);
        Assert.Equal("Alta", respuesta.Dificultad);
        Assert.Equal("Nota", respuesta.Observaciones);
        Assert.True(respuesta.Activo);
    }

    [Fact]
    public async Task Put_ParDuplicado_Devuelve400YSinModificar()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        var (c, d) = await e.CrearComunidadesAsync();
        using var uno = await e.CrearSegmentoAsync(a, b);
        using var dos = await e.CrearSegmentoAsync(c, d);
        var segundo = await dos.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(segundo);
        using var respuesta = await e.Cliente.PutAsJsonAsync($"/api/segmentos/{segundo.IdSegmento}", new { comunidadA = b, comunidadB = a, distanciaKm = 8, tipoCamino = "Sendero", mediosTransporte = new[] { "A pie" } });
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        using var consulta = await e.Cliente.GetAsync($"/api/segmentos/{segundo.IdSegmento}");
        Assert.Equal(c, (await consulta.Content.ReadFromJsonAsync<SegmentoRespuesta>())!.ComunidadA);
    }

    [Fact]
    public async Task Delete_DesactivaLogicamenteYEsIdempotente()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync();
        using var creada = await e.CrearSegmentoAsync(a, b);
        var segmento = await creada.Content.ReadFromJsonAsync<SegmentoRespuesta>();
        Assert.NotNull(segmento);
        using var primera = await e.Cliente.DeleteAsync($"/api/segmentos/{segmento.IdSegmento}");
        using var segunda = await e.Cliente.DeleteAsync($"/api/segmentos/{segmento.IdSegmento}");
        Assert.Equal(HttpStatusCode.NoContent, primera.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, segunda.StatusCode);
        using var consulta = await e.Cliente.GetAsync($"/api/segmentos/{segmento.IdSegmento}");
        Assert.False((await consulta.Content.ReadFromJsonAsync<SegmentoRespuesta>())!.Activo);
    }

    [Fact]
    public async Task Endpoints_PorIdInexistente_Devuelven404()
    {
        await using var e = await Escenario.CrearAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await e.Cliente.GetAsync("/api/segmentos/2147483647")).StatusCode);
        using var put = await e.Cliente.PutAsJsonAsync("/api/segmentos/2147483647", new { comunidadA = 1, comunidadB = 2, distanciaKm = 1, tipoCamino = "Sendero", mediosTransporte = new[] { "A pie" } });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await e.Cliente.DeleteAsync("/api/segmentos/2147483647")).StatusCode);
    }

    private sealed class Escenario : IAsyncDisposable
    {
        private readonly NpgsqlDataSource fuente;
        private readonly NpgsqlConnection conexion;
        private readonly NpgsqlTransaction transaccion;
        private readonly WebApplicationFactory<SegmentosController> fabrica;
        public HttpClient Cliente { get; }

        private Escenario(NpgsqlDataSource fuente, NpgsqlConnection conexion, NpgsqlTransaction transaccion)
        {
            this.fuente = fuente; this.conexion = conexion; this.transaccion = transaccion;
            fabrica = new WebApplicationFactory<SegmentosController>().WithWebHostBuilder(host =>
            {
                host.UseEnvironment("Development");
                host.ConfigureServices(servicios => { servicios.RemoveAll<SikuaRutasDbContext>(); servicios.AddScoped(_ => CrearContexto()); });
            });
            Cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        }

        public static async Task<Escenario> CrearAsync()
        {
            var config = new ConfigurationBuilder().AddUserSecrets<SikuaRutasDbContext>().Build();
            var cadena = config.GetConnectionString("SikuaRutas") ?? throw new InvalidOperationException("Falta ConnectionStrings:SikuaRutas en User Secrets.");
            var datos = new NpgsqlConnectionStringBuilder(cadena);
            if (datos.Database != "sikua_rutas_dev" || datos.Host is not ("localhost" or "127.0.0.1")) throw new InvalidOperationException("Las pruebas requieren sikua_rutas_dev en localhost.");
            var builder = new NpgsqlDataSourceBuilder(cadena); builder.UseNetTopologySuite();
            var fuente = builder.Build(); var conexion = fuente.CreateConnection();
            await conexion.OpenAsync(); var transaccion = await conexion.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
            return new Escenario(fuente, conexion, transaccion);
        }

        public SikuaRutasDbContext CrearContexto()
        {
            var opciones = new DbContextOptionsBuilder<SikuaRutasDbContext>().UseNpgsql(conexion, p => p.UseNetTopologySuite()).Options;
            var db = new SikuaRutasDbContext(opciones); db.Database.UseTransaction(transaccion); return db;
        }

        public async Task<(int A, int B)> CrearComunidadesAsync()
        {
            var sufijo = Guid.NewGuid().ToString("N");
            using var una = await Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = $"Comunidad A {sufijo}" });
            using var otra = await Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = $"Comunidad B {sufijo}" });
            var a = await una.Content.ReadFromJsonAsync<ComunidadRespuesta>(); var b = await otra.Content.ReadFromJsonAsync<ComunidadRespuesta>();
            if (!una.IsSuccessStatusCode || !otra.IsSuccessStatusCode || a is null || b is null) throw new InvalidOperationException("No fue posible crear comunidades para la prueba.");
            return (a.IdComunidad, b.IdComunidad);
        }

        public Task<HttpResponseMessage> CrearSegmentoAsync(int a, int b) => Cliente.PostAsJsonAsync("/api/segmentos", new { comunidadA = a, comunidadB = b, distanciaKm = 1.25, tipoCamino = "Sendero", mediosTransporte = new[] { "A pie" } });

        public async ValueTask DisposeAsync()
        {
            Cliente.Dispose(); await fabrica.DisposeAsync();
            try { await transaccion.DisposeAsync(); } finally { await conexion.DisposeAsync(); await fuente.DisposeAsync(); }
        }
    }
}
