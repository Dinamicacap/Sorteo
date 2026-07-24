using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaRifa.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMediosPagoConfiguracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cuenta1",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Cuenta2",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Cuenta3",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Cuenta4",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MedioPago1",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MedioPago2",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MedioPago3",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MedioPago4",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Titular1",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Titular2",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Titular3",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Titular4",
                table: "Configuracion",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cuenta1",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Cuenta2",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Cuenta3",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Cuenta4",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "MedioPago1",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "MedioPago2",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "MedioPago3",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "MedioPago4",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Titular1",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Titular2",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Titular3",
                table: "Configuracion");

            migrationBuilder.DropColumn(
                name: "Titular4",
                table: "Configuracion");
        }
    }
}
