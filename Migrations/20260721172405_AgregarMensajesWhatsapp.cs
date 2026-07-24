using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaRifa.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMensajesWhatsapp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MensajesWhatsapp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nequi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TitularNequi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Daviplata = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TitularDaviplata = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Llave = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TitularLlave = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajesWhatsapp", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MensajesWhatsapp");
        }
    }
}
