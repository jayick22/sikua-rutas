using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikuaRutas.Api.Modulos.Rutas.Dominio;

namespace SikuaRutas.Api.Infraestructura.Persistencia.Configuraciones;

public sealed class RutaConfiguracion : IEntityTypeConfiguration<Ruta>
{
    public void Configure(EntityTypeBuilder<Ruta> builder)
    {
        builder.ToTable("ruta", tabla => tabla.HasCheckConstraint("ck_ruta_comunidades_distintas", "id_comunidad_origen <> id_comunidad_destino"));
        builder.HasKey(r => r.IdRuta);
        builder.Property(r => r.IdRuta).HasColumnName("id_ruta").ValueGeneratedOnAdd();
        builder.Property(r => r.ComunidadOrigenId).HasColumnName("id_comunidad_origen").IsRequired();
        builder.Property(r => r.ComunidadDestinoId).HasColumnName("id_comunidad_destino").IsRequired();
        builder.Property(r => r.NombrePersonalizado).HasColumnName("nombre_personalizado");
        builder.Property(r => r.Descripcion).HasColumnName("descripcion");
        builder.Property(r => r.Observaciones).HasColumnName("observaciones");
        builder.Property(r => r.EsPrincipal).HasColumnName("es_principal").IsRequired();
        builder.Property(r => r.Activa).HasColumnName("activa").IsRequired();
        builder.Property(r => r.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(r => r.FechaActualizacion).HasColumnName("fecha_actualizacion").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<SikuaRutas.Api.Modulos.Comunidades.Dominio.Comunidad>().WithMany().HasForeignKey(r => r.ComunidadOrigenId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<SikuaRutas.Api.Modulos.Comunidades.Dominio.Comunidad>().WithMany().HasForeignKey(r => r.ComunidadDestinoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(r => r.Segmentos).WithOne(rs => rs.Ruta).HasForeignKey(rs => rs.IdRuta).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(r => new { r.ComunidadOrigenId, r.ComunidadDestinoId }).IsUnique().HasFilter("activa = TRUE AND es_principal = TRUE").HasDatabaseName("ux_ruta_principal_activa_origen_destino");
    }
}
