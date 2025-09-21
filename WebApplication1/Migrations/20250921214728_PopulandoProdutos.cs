using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class PopulandoProdutos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Clientes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.InsertData(
                table: "Produtos",
                columns: new[] { "id_produto", "descricao_produto", "preco_unitario" },
                values: new object[,]
                {
                    { 1, "Mouse USB", 45.00m },
                    { 2, "Teclado Mecânico", 280.00m },
                    { 3, "Monitor LED 24”", 750.00m },
                    { 4, "Headset Gamer", 220.00m },
                    { 5, "Cabo HDMI 2m", 35.00m },
                    { 6, "Pendrive 32GB", 60.00m },
                    { 7, "HD Externo 1TB", 320.00m },
                    { 8, "SSD 480GB", 280.00m },
                    { 9, "Placa de Vídeo GTX 1660", 1600.00m },
                    { 10, "Memória RAM 8GB DDR4", 190.00m },
                    { 11, "Fonte 500W 80 Plus", 270.00m },
                    { 12, "Gabinete Gamer RGB", 420.00m },
                    { 13, "Cadeira Gamer", 1200.00m },
                    { 14, "Notebook i5 8GB 256GB SSD", 3200.00m },
                    { 15, "Impressora Multifuncional", 950.00m },
                    { 16, "Cartucho de Tinta Preto", 120.00m },
                    { 17, "Cabo de Rede Cat6 5m", 45.00m },
                    { 18, "Roteador Wi-Fi Dual Band", 280.00m },
                    { 19, "Webcam Full HD", 160.00m },
                    { 20, "Caixa de Som USB", 90.00m },
                    { 21, "Hub USB 4 portas", 75.00m },
                    { 22, "Cooler para Processador", 150.00m },
                    { 23, "Mousepad Gamer", 65.00m },
                    { 24, "Placa-Mãe DDR4", 780.00m },
                    { 25, "Processador Intel i5 11ª Geração", 1300.00m },
                    { 26, "Estabilizador 1000VA", 420.00m },
                    { 27, "Nobreak 1200VA", 1050.00m },
                    { 28, "Adaptador Bluetooth USB", 50.00m },
                    { 29, "Leitor de Cartão de Memória", 55.00m },
                    { 30, "Suporte para Notebook com Cooler", 110.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Produtos",
                keyColumn: "id_produto",
                keyValue: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Clientes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
