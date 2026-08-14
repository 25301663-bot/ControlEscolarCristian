using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControlEscolarBaseDeDatos.Api.Migrations
{
    /// <inheritdoc />
    public partial class ResetBD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TableCarreras",
                columns: table => new
                {
                    IdCarrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCarrera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estatus = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableCarreras", x => x.IdCarrera);
                });

            migrationBuilder.CreateTable(
                name: "TableEstados",
                columns: table => new
                {
                    IdEstado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableEstados", x => x.IdEstado);
                });

            migrationBuilder.CreateTable(
                name: "TableGenero",
                columns: table => new
                {
                    IdGenero = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Genero = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableGenero", x => x.IdGenero);
                });

            migrationBuilder.CreateTable(
                name: "TableTipoPersonal",
                columns: table => new
                {
                    IdTipo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Personal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableTipoPersonal", x => x.IdTipo);
                });

            migrationBuilder.CreateTable(
                name: "TableMunicipio",
                columns: table => new
                {
                    IdMunicipio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdEstado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableMunicipio", x => x.IdMunicipio);
                    table.ForeignKey(
                        name: "FK_TableMunicipio_TableEstados_IdEstado",
                        column: x => x.IdEstado,
                        principalTable: "TableEstados",
                        principalColumn: "IdEstado",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TableLocalidad",
                columns: table => new
                {
                    IdLocalidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdMunicipio = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableLocalidad", x => x.IdLocalidad);
                    table.ForeignKey(
                        name: "FK_TableLocalidad_TableMunicipio_IdMunicipio",
                        column: x => x.IdMunicipio,
                        principalTable: "TableMunicipio",
                        principalColumn: "IdMunicipio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TableDatosEscuela",
                columns: table => new
                {
                    IdDatosEscuela = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CCT = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Calle = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    NumeroExterior = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NumeroInterior = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CodigoPostal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IdLocalidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableDatosEscuela", x => x.IdDatosEscuela);
                    table.ForeignKey(
                        name: "FK_TableDatosEscuela_TableLocalidad_IdLocalidad",
                        column: x => x.IdLocalidad,
                        principalTable: "TableLocalidad",
                        principalColumn: "IdLocalidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TableDatosPersonales",
                columns: table => new
                {
                    IdDatosPersonales = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "date", nullable: false),
                    CURP = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Calle = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    NumeroExterior = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NumeroInterior = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CodigoPostal = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IdLocalidad = table.Column<int>(type: "int", nullable: false),
                    IdGenero = table.Column<int>(type: "int", nullable: false),
                    GeneroIdGenero = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableDatosPersonales", x => x.IdDatosPersonales);
                    table.ForeignKey(
                        name: "FK_TableDatosPersonales_TableGenero_GeneroIdGenero",
                        column: x => x.GeneroIdGenero,
                        principalTable: "TableGenero",
                        principalColumn: "IdGenero");
                    table.ForeignKey(
                        name: "FK_TableDatosPersonales_TableGenero_IdGenero",
                        column: x => x.IdGenero,
                        principalTable: "TableGenero",
                        principalColumn: "IdGenero",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TableDatosPersonales_TableLocalidad_IdLocalidad",
                        column: x => x.IdLocalidad,
                        principalTable: "TableLocalidad",
                        principalColumn: "IdLocalidad",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TableAlumnos",
                columns: table => new
                {
                    IdAlumno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Matricula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdCarrera = table.Column<int>(type: "int", nullable: false),
                    IdDatosPersonales = table.Column<int>(type: "int", nullable: false),
                    Estatus = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableAlumnos", x => x.IdAlumno);
                    table.ForeignKey(
                        name: "FK_TableAlumnos_TableCarreras_IdCarrera",
                        column: x => x.IdCarrera,
                        principalTable: "TableCarreras",
                        principalColumn: "IdCarrera",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TableAlumnos_TableDatosPersonales_IdDatosPersonales",
                        column: x => x.IdDatosPersonales,
                        principalTable: "TableDatosPersonales",
                        principalColumn: "IdDatosPersonales",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TablePersonal",
                columns: table => new
                {
                    IdPersonal = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDatosPersonales = table.Column<int>(type: "int", nullable: false),
                    IdTipo = table.Column<int>(type: "int", nullable: false),
                    ClaveEmpleado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estatus = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TablePersonal", x => x.IdPersonal);
                    table.ForeignKey(
                        name: "FK_TablePersonal_TableDatosPersonales_IdDatosPersonales",
                        column: x => x.IdDatosPersonales,
                        principalTable: "TableDatosPersonales",
                        principalColumn: "IdDatosPersonales",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TablePersonal_TableTipoPersonal_IdTipo",
                        column: x => x.IdTipo,
                        principalTable: "TableTipoPersonal",
                        principalColumn: "IdTipo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TableAlumnos_IdCarrera",
                table: "TableAlumnos",
                column: "IdCarrera");

            migrationBuilder.CreateIndex(
                name: "IX_TableAlumnos_IdDatosPersonales",
                table: "TableAlumnos",
                column: "IdDatosPersonales",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableAlumnos_Matricula",
                table: "TableAlumnos",
                column: "Matricula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableCarreras_NombreCarrera",
                table: "TableCarreras",
                column: "NombreCarrera",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosEscuela_CCT",
                table: "TableDatosEscuela",
                column: "CCT",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosEscuela_IdLocalidad",
                table: "TableDatosEscuela",
                column: "IdLocalidad");

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosPersonales_CURP",
                table: "TableDatosPersonales",
                column: "CURP",
                unique: true,
                filter: "[CURP] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosPersonales_GeneroIdGenero",
                table: "TableDatosPersonales",
                column: "GeneroIdGenero");

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosPersonales_IdGenero",
                table: "TableDatosPersonales",
                column: "IdGenero");

            migrationBuilder.CreateIndex(
                name: "IX_TableDatosPersonales_IdLocalidad",
                table: "TableDatosPersonales",
                column: "IdLocalidad");

            migrationBuilder.CreateIndex(
                name: "IX_TableEstados_Nombre",
                table: "TableEstados",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableGenero_Genero",
                table: "TableGenero",
                column: "Genero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TableLocalidad_IdMunicipio",
                table: "TableLocalidad",
                column: "IdMunicipio");

            migrationBuilder.CreateIndex(
                name: "IX_TableMunicipio_IdEstado",
                table: "TableMunicipio",
                column: "IdEstado");

            migrationBuilder.CreateIndex(
                name: "IX_TablePersonal_ClaveEmpleado",
                table: "TablePersonal",
                column: "ClaveEmpleado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TablePersonal_IdDatosPersonales",
                table: "TablePersonal",
                column: "IdDatosPersonales",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TablePersonal_IdTipo",
                table: "TablePersonal",
                column: "IdTipo");

            migrationBuilder.CreateIndex(
                name: "IX_TableTipoPersonal_Personal",
                table: "TableTipoPersonal",
                column: "Personal",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TableAlumnos");

            migrationBuilder.DropTable(
                name: "TableDatosEscuela");

            migrationBuilder.DropTable(
                name: "TablePersonal");

            migrationBuilder.DropTable(
                name: "TableCarreras");

            migrationBuilder.DropTable(
                name: "TableDatosPersonales");

            migrationBuilder.DropTable(
                name: "TableTipoPersonal");

            migrationBuilder.DropTable(
                name: "TableGenero");

            migrationBuilder.DropTable(
                name: "TableLocalidad");

            migrationBuilder.DropTable(
                name: "TableMunicipio");

            migrationBuilder.DropTable(
                name: "TableEstados");
        }
    }
}
