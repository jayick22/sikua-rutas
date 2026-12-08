using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SikuaRutas.Api.Modulos.Comunidades.Dominio;

namespace SikuaRutas.Api.Infraestructura.Persistencia.Configuraciones;

public sealed class ComunidadConfiguracion : IEntityTypeConfiguration<Comunidad>
{
    public void Configure(EntityTypeBuilder<Comunidad> builder)
    {
        builder.ToTable("comunidad", tabla => tabla.HasCheckConstraint("ck_comunidad_nombre", "nombre ~ '[^[:space:]]'"));
        builder.HasKey(c => c.IdComunidad);

        builder.Property(c => c.IdComunidad).HasColumnName("id_comunidad").ValueGeneratedOnAdd();
        builder.Property(c => c.Nombre).HasColumnName("nombre").IsRequired();
        builder.Property(c => c.NombreAlternativo).HasColumnName("nombre_alternativo");
        builder.Property(c => c.Descripcion).HasColumnName("descripcion");
        builder.Property(c => c.Ubicacion).HasColumnName("ubicacion").HasColumnType("geometry(Point,4326)");
        builder.Property(c => c.Observaciones).HasColumnName("observaciones");
        builder.Property(c => c.Activa).HasColumnName("activa").IsRequired();
        builder.Property(c => c.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(c => c.FechaActualizacion).HasColumnName("fecha_actualizacion").HasColumnType("timestamp with time zone").IsRequired();
    }
}