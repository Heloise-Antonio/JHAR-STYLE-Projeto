using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoFinal_API.Migrations
{
    /// <inheritdoc />
    public partial class alterandobancodedados01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagem",
                table: "tbItemCarrinho");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Imagem",
                table: "tbItemCarrinho",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
