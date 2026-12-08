using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikuaRutas.Api.Modulos.Rutas.Dominio;

namespace SikuaRutas.Api.Infraestructura.Persistencia.Configuraciones;

public sealed class RutaSegmentoConfiguracion : IEntityTypeConfiguration<RutaSegmento>
{
    public void Configure(EntityTypeBuilder<RutaSegmento> builder)
    {
        builder.ToTable("ruta_segmento", tabla =>
        {
            tabla.HasCheckConstraint("ck_ruta_segmento_orden", "orden > 0");
            tabla.HasCheckConstraint("ck_ruta_segmento_sentido", "sentido IN ('A_B', 'B_A')");
        });
        builder.HasKey(rs => new { rs.IdRuta, rs.Orden });
        builder.Property(rs => rs.IdRuta).HasColumnName("id_ruta");
        builder.Property(rs => rs.Orden).HasColumnName("orden");
        builder.Property(rs => rs.IdSegmento).HasColumnName("id_segmento");
        builder.Property(rs => rs.Sentido).HasColumnName("sentido").IsRequired();
        builder.HasOne(rs => rs.Segmento).WithMany().HasForeignKey(rs => rs.IdSegmento).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(rs => new { rs.IdRuta, rs.IdSegmento }).IsUnique().HasDatabaseName("ux_ruta_segmento_sin_repetir");
        builder.HasIndex(rs => rs.IdSegmento).HasDatabaseName("ix_ruta_segmento_id_segmento");
    }
}
