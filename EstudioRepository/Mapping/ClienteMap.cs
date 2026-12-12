using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Cliente");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.CPF)
                .IsRequired(true)
                .HasMaxLength(14);
            builder.Property(x => x.Telefone)
                .IsRequired(true)
                .HasMaxLength(20);
            builder.Property(x => x.Email)
                .IsRequired(true)
                .HasMaxLength(100);
        }
    }
}
