using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebApplication1.Data.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.Property(e => e.Id).HasColumnName("id_cliente");
            builder.Property(e => e.Nome).HasMaxLength(50);
            builder.HasData(new List<Cliente> {
                new Cliente { Id = 1, Nome = "ADM", Password = "adm123"}
            });

        }
    }
}
