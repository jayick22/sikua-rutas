using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikuaRutas.Api.Infraestructura.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class CrearComunidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
