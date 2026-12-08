using Microsoft.EntityFrameworkCore;
using SikuaRutas.Api.Modulos.Comunidades.Dominio;
using SikuaRutas.Api.Modulos.Segmentos.Dominio;
using SikuaRutas.Api.Modulos.Rutas.Dominio;

namespace SikuaRutas.Api.Infraestructura.Persistencia;

public sealed class SikuaRutasDbContext : DbContext
{
    public SikuaRutasDbContext(DbContextOptions<SikuaRutasDbContext> options) : base(options) { }

    public DbSet<Comunidad> Comunidades => Set<Comunidad>();
    public DbSet<Segmento> Segmentos => Set<Segmento>();
    public DbSet<Ruta> Rutas => Set<Ruta>();
    public DbSet<RutaSegmento> RutaSegmentos => Set<RutaSegmento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SikuaRutasDbContext).Assembly);
    }
}
