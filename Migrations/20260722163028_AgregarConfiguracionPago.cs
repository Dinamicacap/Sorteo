using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaRifa.Migrations
{
    /// <inheritdoc />
    public partial class AgregarConfiguracionPago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConfiguracionPagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Banco1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoCuenta1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cuenta1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Titular1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banco2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoCuenta2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cuenta2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Titular2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banco3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoCuenta3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cuenta3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Titular3 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionPagos", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionPagos");
        }
    }
}
