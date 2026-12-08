using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SikuaRutas.Api.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarTablaSegmento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "segmento",
                columns: table => new
                {
                    id_segmento = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_comunidad_a = table.Column<int>(type: "integer", nullable: false),
                    id_comunidad_b = table.Column<int>(type: "integer", nullable: false),
                    distancia_km = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    tipo_camino = table.Column<string>(type: "text", nullable: false),
                    medios_transporte = table.Column<string[]>(type: "text[]", nullable: false),
                    dificultad = table.Column<string>(type: "text", nullable: true),
                    condicion_actual = table.Column<string>(type: "text", nullable: true),
                    caracteristicas = table.Column<string[]>(type: "text[]", nullable: false),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    fecha_ultima_verificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    geometria = table.Column<LineString>(type: "geometry(LineString,4326)", nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_segmento", x => x.id_segmento);
                    table.CheckConstraint("ck_segmento_comunidades_distintas", "id_comunidad_a <> id_comunidad_b");
                    table.CheckConstraint("ck_segmento_distancia_positiva", "distancia_km > 0");
                    table.CheckConstraint("ck_segmento_medios_transporte", "COALESCE(array_length(medios_transporte, 1), 0) >= 1");
                    table.CheckConstraint("ck_segmento_tipo_camino", "tipo_camino ~ '[^[:space:]]'");
                    table.ForeignKey(
                        name: "FK_segmento_comunidad_id_comunidad_a",
                        column: x => x.id_comunidad_a,
                        principalTable: "comunidad",
                        principalColumn: "id_comunidad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_segmento_comunidad_id_comunidad_b",
                        column: x => x.id_comunidad_b,
                        principalTable: "comunidad",
                        principalColumn: "id_comunidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_segmento_id_comunidad_b",
                table: "segmento",
                column: "id_comunidad_b");

            migrationBuilder.CreateIndex(
                name: "ux_segmento_comunidades_activo",
                table: "segmento",
                columns: new[] { "id_comunidad_a", "id_comunidad_b" },
                unique: true,
                filter: "activo = TRUE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "segmento");
        }
    }
}
