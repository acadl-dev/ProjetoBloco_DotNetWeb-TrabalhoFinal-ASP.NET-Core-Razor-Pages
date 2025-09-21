using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Data.Configurations
{
    public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
    {
        public void Configure(EntityTypeBuilder<ItemPedido> builder) { 
            builder.Property(e => e.Id).HasColumnName("id_item_pedido");
            builder.Property(e => e.Quantidade).HasColumnName("quantidade");
            builder.Property(e => e.PrecoUnitario).HasColumnName("preco_unitario").HasColumnType("decimal(10,2)");
        }
    }
}
