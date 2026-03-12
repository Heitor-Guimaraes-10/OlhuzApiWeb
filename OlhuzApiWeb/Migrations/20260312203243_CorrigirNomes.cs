using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OlhuzApiWeb.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirNomes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Configuracao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeituraAtiva = table.Column<bool>(type: "bit", nullable: false),
                    VelocidadeLeitura = table.Column<double>(type: "float", nullable: false),
                    VozSintetica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Volume = table.Column<int>(type: "int", nullable: false),
                    VibracaoAtiva = table.Column<bool>(type: "bit", nullable: false),
                    ModoExibicao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuracao", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Configuracao");
        }
    }
}
