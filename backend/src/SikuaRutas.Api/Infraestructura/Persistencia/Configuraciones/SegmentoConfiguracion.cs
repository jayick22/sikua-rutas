using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikuaRutas.Api.Modulos.Segmentos.Dominio;

namespace SikuaRutas.Api.Infraestructura.Persistencia.Configuraciones;

public sealed class SegmentoConfiguracion : IEntityTypeConfiguration<Segmento>
{
    public void Configure(EntityTypeBuilder<Segmento> builder)
    {
        builder.ToTable("segmento", tabla =>
        {
            tabla.HasCheckConstraint("ck_segmento_comunidades_distintas", "id_comunidad_a <> id_comunidad_b");
            tabla.HasCheckConstraint("ck_segmento_distancia_positiva", "distancia_km > 0");
            tabla.HasCheckConstraint("ck_segmento_tipo_camino", "tipo_camino ~ '[^[:space:]]'");
            tabla.HasCheckConstraint("ck_segmento_medios_transporte", "COALESCE(array_length(medios_transporte, 1), 0) >= 1");
        });
        builder.HasKey(s => s.IdSegmento);
        builder.Property(s => s.IdSegmento).HasColumnName("id_segmento").ValueGeneratedOnAdd();
        builder.Property(s => s.ComunidadAId).HasColumnName("id_comunidad_a").IsRequired();
        builder.Property(s => s.ComunidadBId).HasColumnName("id_comunidad_b").IsRequired();
        builder.Property(s => s.DistanciaKm).HasColumnName("distancia_km").HasPrecision(10, 3).IsRequired();
        builder.Property(s => s.TipoCamino).HasColumnName("tipo_camino").IsRequired();
        builder.Property(s => s.MediosTransporte).HasColumnName("medios_transporte").HasColumnType("text[]").IsRequired();
        builder.Property(s => s.Dificultad).HasColumnName("dificultad");
        builder.Property(s => s.CondicionActual).HasColumnName("condicion_actual");
        builder.Property(s => s.Caracteristicas).HasColumnName("caracteristicas").HasColumnType("text[]").IsRequired();
        builder.Property(s => s.Observaciones).HasColumnName("observaciones");
        builder.Property(s => s.FechaUltimaVerificacion).HasColumnName("fecha_ultima_verificacion").HasColumnType("timestamp with time zone");
        builder.Property(s => s.Geometria).HasColumnName("geometria").HasColumnType("geometry(LineString,4326)");
        builder.Property(s => s.Activo).HasColumnName("activo").IsRequired();
        builder.Property(s => s.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(s => s.FechaActualizacion).HasColumnName("fecha_actualizacion").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<SikuaRutas.Api.Modulos.Comunidades.Dominio.Comunidad>().WithMany().HasForeignKey(s => s.ComunidadAId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SikuaRutas.Api.Modulos.Comunidades.Dominio.Comunidad>().WithMany().HasForeignKey(s => s.ComunidadBId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.ComunidadAId, s.ComunidadBId }).IsUnique().HasFilter("activo = TRUE").HasDatabaseName("ux_segmento_comunidades_activo");
    }
}
