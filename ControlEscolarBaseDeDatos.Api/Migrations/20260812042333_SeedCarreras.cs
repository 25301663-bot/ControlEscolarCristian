using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ControlEscolarBaseDeDatos.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedCarreras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TableCarreras",
                columns: new[] { "IdCarrera", "Estatus", "NombreCarrera" },
                values: new object[,]
                {
                    { 1, true, "Desarrollo de Software Multiplataforma" },
                    { 2, true, "Mecatrónica" },
                    { 3, true, "Tecnologías de la Información" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TableCarreras",
                keyColumn: "IdCarrera",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TableCarreras",
                keyColumn: "IdCarrera",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TableCarreras",
                keyColumn: "IdCarrera",
                keyValue: 3);
        }
    }
}
