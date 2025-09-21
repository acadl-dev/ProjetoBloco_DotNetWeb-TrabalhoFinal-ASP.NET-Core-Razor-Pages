using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Data.Configurations
{
    public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.Property(e => e.Id).HasColumnName("id_produto");
            builder.Property(e => e.Nome).HasColumnName("descricao_produto");
            builder.Property(e => e.PrecoUnitario).HasColumnName("preco_unitario").HasColumnType("decimal(10,2)");
            builder.HasData(new List<Produto> {
                new Produto { Id = 1, Nome = "Mouse USB", PrecoUnitario = 45.00m },
                new Produto { Id = 2, Nome = "Teclado Mecânico", PrecoUnitario = 280.00m },
                new Produto { Id = 3, Nome = "Monitor LED 24”", PrecoUnitario = 750.00m },
                new Produto { Id = 4, Nome = "Headset Gamer", PrecoUnitario = 220.00m },
                new Produto { Id = 5, Nome = "Cabo HDMI 2m", PrecoUnitario = 35.00m },
                new Produto { Id = 6, Nome = "Pendrive 32GB", PrecoUnitario = 60.00m },
                new Produto { Id = 7, Nome = "HD Externo 1TB", PrecoUnitario = 320.00m },
                new Produto { Id = 8, Nome = "SSD 480GB", PrecoUnitario = 280.00m },
                new Produto { Id = 9, Nome = "Placa de Vídeo GTX 1660", PrecoUnitario = 1600.00m },
                new Produto { Id = 10, Nome = "Memória RAM 8GB DDR4", PrecoUnitario = 190.00m },
                new Produto { Id = 11, Nome = "Fonte 500W 80 Plus", PrecoUnitario = 270.00m },
                new Produto { Id = 12, Nome = "Gabinete Gamer RGB", PrecoUnitario = 420.00m },
                new Produto { Id = 13, Nome = "Cadeira Gamer", PrecoUnitario = 1200.00m },
                new Produto { Id = 14, Nome = "Notebook i5 8GB 256GB SSD", PrecoUnitario = 3200.00m },
                new Produto { Id = 15, Nome = "Impressora Multifuncional", PrecoUnitario = 950.00m },
                new Produto { Id = 16, Nome = "Cartucho de Tinta Preto", PrecoUnitario = 120.00m },
                new Produto { Id = 17, Nome = "Cabo de Rede Cat6 5m", PrecoUnitario = 45.00m },
                new Produto { Id = 18, Nome = "Roteador Wi-Fi Dual Band", PrecoUnitario = 280.00m },
                new Produto { Id = 19, Nome = "Webcam Full HD", PrecoUnitario = 160.00m },
                new Produto { Id = 20, Nome = "Caixa de Som USB", PrecoUnitario = 90.00m },
                new Produto { Id = 21, Nome = "Hub USB 4 portas", PrecoUnitario = 75.00m },
                new Produto { Id = 22, Nome = "Cooler para Processador", PrecoUnitario = 150.00m },
                new Produto { Id = 23, Nome = "Mousepad Gamer", PrecoUnitario = 65.00m },
                new Produto { Id = 24, Nome = "Placa-Mãe DDR4", PrecoUnitario = 780.00m },
                new Produto { Id = 25, Nome = "Processador Intel i5 11ª Geração", PrecoUnitario = 1300.00m },
                new Produto { Id = 26, Nome = "Estabilizador 1000VA", PrecoUnitario = 420.00m },
                new Produto { Id = 27, Nome = "Nobreak 1200VA", PrecoUnitario = 1050.00m },
                new Produto { Id = 28, Nome = "Adaptador Bluetooth USB", PrecoUnitario = 50.00m },
                new Produto { Id = 29, Nome = "Leitor de Cartão de Memória", PrecoUnitario = 55.00m },
                new Produto { Id = 30, Nome = "Suporte para Notebook com Cooler", PrecoUnitario = 110.00m }
            });

        }
    }
}
