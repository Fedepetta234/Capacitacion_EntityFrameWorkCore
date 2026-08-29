using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Capacitacion.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cursos",
                columns: new[] { "Id", "Descripcion", "Duracion", "Nombre" },
                values: new object[] { 3, "ORM para .NET", 30, "Curso de Entity Framework Core" });
        }
    }
}
