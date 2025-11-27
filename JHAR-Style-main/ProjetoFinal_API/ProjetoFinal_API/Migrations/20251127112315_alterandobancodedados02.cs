 using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoFinal_API.Migrations
{
    /// <inheritdoc />
    public partial class alterandobancodedados02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tamanho",
                table: "tbPedido");

            migrationBuilder.DropColumn(
                name: "tamanho",
                table: "tbItemPedido");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tamanho",
                table: "tbPedido",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "tamanho",
                table: "tbItemPedido",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
