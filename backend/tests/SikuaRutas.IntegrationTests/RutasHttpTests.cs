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
using SikuaRutas.Api.Modulos.Rutas.Controllers;
using SikuaRutas.Api.Modulos.Rutas.Contratos;
using SikuaRutas.Api.Modulos.Segmentos.Contratos;

namespace SikuaRutas.IntegrationTests;

public sealed class RutasHttpTests
{
    [Fact]
    public async Task Post_Valida_CalculaDistanciaYDevuelveSentidoYComunidades()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b, c) = await e.CrearTresComunidadesAsync();
        var ab = await e.CrearSegmentoAsync(a, b);
        var bc = await e.CrearSegmentoAsync(b, c);
        using var respuesta = await e.CrearRutaAsync(a, c, true, (ab.IdSegmento, 1, "A_B"), (bc.IdSegmento, 2, "A_B"));
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var ruta = await respuesta.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(ruta);
        Assert.True(ruta.EsPrincipal);
        Assert.True(ruta.Activa);
        Assert.Equal(2.5m, ruta.DistanciaTotalKm);
        Assert.Equal(new[] { 1, 2 }, ruta.Segmentos.Select(s => s.Orden));
        Assert.Equal(new[] { a, b, c }, new[] { ruta.Segmentos[0].ComunidadOrigen, ruta.Segmentos[0].ComunidadDestino, ruta.Segmentos[1].ComunidadDestino });
        Assert.Equal(new[] { "A_B", "A_B" }, ruta.Segmentos.Select(s => s.Sentido));
    }

    [Fact]
    public async Task Post_RecorreSegmentosBidireccionalesEnSentidoInverso()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b, c) = await e.CrearTresComunidadesAsync();
        var ab = await e.CrearSegmentoAsync(a, b);
        var bc = await e.CrearSegmentoAsync(b, c);
        using var respuesta = await e.CrearRutaAsync(c, a, false, (bc.IdSegmento, 1, "B_A"), (ab.IdSegmento, 2, "B_A"));
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var ruta = await respuesta.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(ruta);
        Assert.Equal(new[] { c, b, a }, new[] { ruta.Segmentos[0].ComunidadOrigen, ruta.Segmentos[0].ComunidadDestino, ruta.Segmentos[1].ComunidadDestino });
    }

    [Fact]
    public async Task Post_ContinuidadIncorrecta_Devuelve400()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b, c) = await e.CrearTresComunidadesAsync();
        var ab = await e.CrearSegmentoAsync(a, b);
        var bc = await e.CrearSegmentoAsync(b, c);
        using var respuesta = await e.CrearRutaAsync(a, c, false, (ab.IdSegmento, 1, "A_B"), (bc.IdSegmento, 2, "B_A"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.NotNull(await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>());
    }

    [Theory]
    [InlineData("{\"comunidadOrigen\":1,\"comunidadDestino\":2,\"esPrincipal\":false,\"segmentos\":[]}")]
    [InlineData("{\"comunidadOrigen\":1,\"comunidadDestino\":1,\"esPrincipal\":false,\"segmentos\":[{\"idSegmento\":1,\"orden\":1,\"sentido\":\"A_B\"}]}")]
    [InlineData("{\"comunidadOrigen\":1,\"comunidadDestino\":2,\"esPrincipal\":false,\"segmentos\":[{\"idSegmento\":1,\"orden\":0,\"sentido\":\"A_B\"}]}")]
    [InlineData("{\"comunidadOrigen\":1,\"comunidadDestino\":2,\"esPrincipal\":false,\"segmentos\":[{\"idSegmento\":1,\"orden\":1,\"sentido\":\"INVERTIDO\"}]}")]
    public async Task Post_ContratoInvalido_Devuelve400(string json)
    {
        await using var e = await Escenario.CrearAsync();
        using var respuesta = await e.Cliente.PostAsync("/api/rutas", new StringContent(json, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Post_NoPermiteDosRutasPrincipalesPeroSiAlternativas()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync(2);
        var ab = await e.CrearSegmentoAsync(a, b);
        using var principal = await e.CrearRutaAsync(a, b, true, (ab.IdSegmento, 1, "A_B"));
        using var alternativa = await e.CrearRutaAsync(a, b, false, (ab.IdSegmento, 1, "A_B"));
        using var segundaPrincipal = await e.CrearRutaAsync(a, b, true, (ab.IdSegmento, 1, "A_B"));
        Assert.Equal(HttpStatusCode.Created, principal.StatusCode);
        Assert.Equal(HttpStatusCode.Created, alternativa.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, segundaPrincipal.StatusCode);
        using var busqueda = await e.Cliente.GetAsync($"/api/rutas/buscar?origen={a}&destino={b}");
        Assert.Equal(HttpStatusCode.OK, busqueda.StatusCode);
        var resultados = await busqueda.Content.ReadFromJsonAsync<List<RutaRespuesta>>();
        Assert.NotNull(resultados);
        Assert.Equal(2, resultados.Count);
        Assert.True(resultados[0].EsPrincipal);
    }

    [Fact]
    public async Task Buscar_EsDireccionalYExacta()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync(2);
        var ab = await e.CrearSegmentoAsync(a, b);
        using var creada = await e.CrearRutaAsync(a, b, false, (ab.IdSegmento, 1, "A_B"));
        using var directa = await e.Cliente.GetAsync($"/api/rutas/buscar?origen={a}&destino={b}");
        using var inversa = await e.Cliente.GetAsync($"/api/rutas/buscar?origen={b}&destino={a}");
        Assert.Single((await directa.Content.ReadFromJsonAsync<List<RutaRespuesta>>())!);
        Assert.Empty((await inversa.Content.ReadFromJsonAsync<List<RutaRespuesta>>())!);
    }

    [Fact]
    public async Task Put_ActualizaDatosYComposicionSinCambiarId()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b, c) = await e.CrearTresComunidadesAsync();
        var ab = await e.CrearSegmentoAsync(a, b);
        var bc = await e.CrearSegmentoAsync(b, c);
        using var creada = await e.CrearRutaAsync(a, b, false, (ab.IdSegmento, 1, "A_B"));
        var original = await creada.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(original);
        using var editada = await e.Cliente.PutAsJsonAsync($"/api/rutas/{original.IdRuta}", new { comunidadOrigen = a, comunidadDestino = c, nombrePersonalizado = "  Ruta alterna  ", descripcion = "  Descripción  ", observaciones = "   ", esPrincipal = true, segmentos = new[] { new { idSegmento = ab.IdSegmento, orden = 1, sentido = "A_B" }, new { idSegmento = bc.IdSegmento, orden = 2, sentido = "A_B" } } });
        Assert.Equal(HttpStatusCode.OK, editada.StatusCode);
        var respuesta = await editada.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(respuesta);
        Assert.Equal(original.IdRuta, respuesta.IdRuta);
        Assert.Equal("Ruta alterna", respuesta.NombrePersonalizado);
        Assert.Null(respuesta.Observaciones);
        Assert.Equal(2.5m, respuesta.DistanciaTotalKm);
        Assert.Equal(2, respuesta.Segmentos.Count);
    }

    [Fact]
    public async Task DeleteSegmento_SeBloqueaMientrasUnaRutaEsteActiva()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync(2);
        var ab = await e.CrearSegmentoAsync(a, b);
        using var creada = await e.CrearRutaAsync(a, b, false, (ab.IdSegmento, 1, "A_B"));
        var ruta = await creada.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(ruta);
        using var bloqueada = await e.Cliente.DeleteAsync($"/api/segmentos/{ab.IdSegmento}");
        Assert.Equal(HttpStatusCode.BadRequest, bloqueada.StatusCode);
        var problema = await bloqueada.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problema);
        Assert.Contains(ruta.IdRuta.ToString(), string.Join(" ", problema.Errors.Values.SelectMany(v => v)));
    }

    [Fact]
    public async Task DeleteRuta_DesactivaLogicamenteYLiberaSegmentoParaDesactivar()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync(2);
        var ab = await e.CrearSegmentoAsync(a, b);
        using var creada = await e.CrearRutaAsync(a, b, true, (ab.IdSegmento, 1, "A_B"));
        var ruta = await creada.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(ruta);
        using var desactivada = await e.Cliente.DeleteAsync($"/api/rutas/{ruta.IdRuta}");
        Assert.Equal(HttpStatusCode.NoContent, desactivada.StatusCode);
        using var segmentoDesactivado = await e.Cliente.DeleteAsync($"/api/segmentos/{ab.IdSegmento}");
        Assert.Equal(HttpStatusCode.NoContent, segmentoDesactivado.StatusCode);
        using var consulta = await e.Cliente.GetAsync($"/api/rutas/{ruta.IdRuta}");
        Assert.False((await consulta.Content.ReadFromJsonAsync<RutaRespuesta>())!.Activa);
    }

    [Fact]
    public async Task Get_ListarYBuscarDevuelveDetalleEInexistentes404()
    {
        await using var e = await Escenario.CrearAsync();
        var (a, b) = await e.CrearComunidadesAsync(2);
        var ab = await e.CrearSegmentoAsync(a, b);
        using var creada = await e.CrearRutaAsync(a, b, false, (ab.IdSegmento, 1, "A_B"));
        var ruta = await creada.Content.ReadFromJsonAsync<RutaRespuesta>();
        Assert.NotNull(ruta);
        Assert.Equal(HttpStatusCode.OK, (await e.Cliente.GetAsync($"/api/rutas/{ruta.IdRuta}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await e.Cliente.GetAsync("/api/rutas")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await e.Cliente.GetAsync("/api/rutas/2147483647")).StatusCode);
        using var inexistente = await e.Cliente.PutAsJsonAsync("/api/rutas/2147483647", new { comunidadOrigen = a, comunidadDestino = b, esPrincipal = false, segmentos = new[] { new { idSegmento = ab.IdSegmento, orden = 1, sentido = "A_B" } } });
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await e.Cliente.DeleteAsync("/api/rutas/2147483647")).StatusCode);
    }

    private sealed class Escenario : IAsyncDisposable
    {
        private readonly NpgsqlDataSource fuente;
        private readonly NpgsqlConnection conexion;
        private readonly NpgsqlTransaction transaccion;
        private readonly WebApplicationFactory<RutasController> fabrica;
        public HttpClient Cliente { get; }

        private Escenario(NpgsqlDataSource fuente, NpgsqlConnection conexion, NpgsqlTransaction transaccion)
        {
            this.fuente = fuente; this.conexion = conexion; this.transaccion = transaccion;
            fabrica = new WebApplicationFactory<RutasController>().WithWebHostBuilder(host =>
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

        public async Task<(int A, int B)> CrearComunidadesAsync(int cantidad)
        {
            var ids = new List<int>(); var sufijo = Guid.NewGuid().ToString("N");
            for (var i = 0; i < cantidad; i++)
            {
                using var respuesta = await Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = $"Comunidad ruta {sufijo} {i}" });
                var comunidad = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
                if (!respuesta.IsSuccessStatusCode || comunidad is null) throw new InvalidOperationException("No fue posible crear comunidades para la prueba.");
                ids.Add(comunidad.IdComunidad);
            }
            return (ids[0], ids[1]);
        }

        public async Task<(int A, int B, int C)> CrearTresComunidadesAsync()
        {
            var ids = new List<int>(); var sufijo = Guid.NewGuid().ToString("N");
            for (var i = 0; i < 3; i++)
            {
                using var respuesta = await Cliente.PostAsJsonAsync("/api/comunidades", new { nombre = $"Comunidad ruta {sufijo} {i}" });
                var comunidad = await respuesta.Content.ReadFromJsonAsync<ComunidadRespuesta>();
                if (!respuesta.IsSuccessStatusCode || comunidad is null) throw new InvalidOperationException("No fue posible crear comunidades para la prueba.");
                ids.Add(comunidad.IdComunidad);
            }
            return (ids[0], ids[1], ids[2]);
        }

        public async Task<SegmentoRespuesta> CrearSegmentoAsync(int a, int b)
        {
            using var respuesta = await Cliente.PostAsJsonAsync("/api/segmentos", new { comunidadA = a, comunidadB = b, distanciaKm = 1.25, tipoCamino = "Sendero", mediosTransporte = new[] { "A pie" } });
            var segmento = await respuesta.Content.ReadFromJsonAsync<SegmentoRespuesta>();
            if (!respuesta.IsSuccessStatusCode || segmento is null) throw new InvalidOperationException("No fue posible crear un segmento para la prueba.");
            return segmento;
        }

        public Task<HttpResponseMessage> CrearRutaAsync(int origen, int destino, bool principal, params (int Id, int Orden, string Sentido)[] segmentos)
        {
            var tramos = segmentos.Select(s => new { idSegmento = s.Id, orden = s.Orden, sentido = s.Sentido }).ToArray();
            return CrearRutaConDiagnosticoAsync(origen, destino, principal, tramos);
        }

        private async Task<HttpResponseMessage> CrearRutaConDiagnosticoAsync(int origen, int destino, bool principal, object[] tramos)
        {
            var respuesta = await Cliente.PostAsJsonAsync("/api/rutas", new { comunidadOrigen = origen, comunidadDestino = destino, nombrePersonalizado = "Ruta de prueba", descripcion = "Descripción", observaciones = (string?)null, esPrincipal = principal, segmentos = tramos });
            if (respuesta.StatusCode == HttpStatusCode.InternalServerError) throw new InvalidOperationException(await respuesta.Content.ReadAsStringAsync());
            return respuesta;
        }

        public async ValueTask DisposeAsync()
        {
            Cliente.Dispose(); await fabrica.DisposeAsync();
            try { await transaccion.DisposeAsync(); } finally { await conexion.DisposeAsync(); await fuente.DisposeAsync(); }
        }
    }
}
