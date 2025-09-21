using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication1.Models;

namespace WebApplication1.Data.Configurations
{
    public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.Property(e => e.Id).HasColumnName("id_pedido");
            builder.Property(e => e.Status).HasMaxLength(20);
            builder.Property(e => e.Status).HasColumnName("status");
            builder.Property(e => e.DataCriacao).HasColumnName("data_criacao").HasColumnType("datetime");
            builder.Property(e => e.ValorTotal).HasColumnName("valor_total").HasColumnType("decimal(10,2)");
        }
    }
}
