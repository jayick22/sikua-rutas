using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SikuaRutas.Api.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarRutasYRelacionRutaSegmento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ruta",
                columns: table => new
                {
                    id_ruta = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_comunidad_origen = table.Column<int>(type: "integer", nullable: false),
                    id_comunidad_destino = table.Column<int>(type: "integer", nullable: false),
                    nombre_personalizado = table.Column<string>(type: "text", nullable: true),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false),
                    activa = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_actualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ruta", x => x.id_ruta);
                    table.CheckConstraint("ck_ruta_comunidades_distintas", "id_comunidad_origen <> id_comunidad_destino");
                    table.ForeignKey(
                        name: "FK_ruta_comunidad_id_comunidad_destino",
                        column: x => x.id_comunidad_destino,
                        principalTable: "comunidad",
                        principalColumn: "id_comunidad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ruta_comunidad_id_comunidad_origen",
                        column: x => x.id_comunidad_origen,
                        principalTable: "comunidad",
                        principalColumn: "id_comunidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ruta_segmento",
                columns: table => new
                {
                    id_ruta = table.Column<int>(type: "integer", nullable: false),
                    orden = table.Column<int>(type: "integer", nullable: false),
                    id_segmento = table.Column<int>(type: "integer", nullable: false),
                    sentido = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ruta_segmento", x => new { x.id_ruta, x.orden });
                    table.CheckConstraint("ck_ruta_segmento_orden", "orden > 0");
                    table.CheckConstraint("ck_ruta_segmento_sentido", "sentido IN ('A_B', 'B_A')");
                    table.ForeignKey(
                        name: "FK_ruta_segmento_ruta_id_ruta",
                        column: x => x.id_ruta,
                        principalTable: "ruta",
                        principalColumn: "id_ruta",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ruta_segmento_segmento_id_segmento",
                        column: x => x.id_segmento,
                        principalTable: "segmento",
                        principalColumn: "id_segmento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ruta_id_comunidad_destino",
                table: "ruta",
                column: "id_comunidad_destino");

            migrationBuilder.CreateIndex(
                name: "ux_ruta_principal_activa_origen_destino",
                table: "ruta",
                columns: new[] { "id_comunidad_origen", "id_comunidad_destino" },
                unique: true,
                filter: "activa = TRUE AND es_principal = TRUE");

            migrationBuilder.CreateIndex(
                name: "ix_ruta_segmento_id_segmento",
                table: "ruta_segmento",
                column: "id_segmento");

            migrationBuilder.CreateIndex(
                name: "ux_ruta_segmento_sin_repetir",
                table: "ruta_segmento",
                columns: new[] { "id_ruta", "id_segmento" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ruta_segmento");

            migrationBuilder.DropTable(
                name: "ruta");
        }
    }
}
