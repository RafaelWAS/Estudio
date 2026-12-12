using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class EquipamentoMap : IEntityTypeConfiguration<Equipamento>
    {
        public void Configure(EntityTypeBuilder<Equipamento> builder)
        {
            builder.ToTable("Equipamento");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.Marca)
                .IsRequired(true)
                .HasMaxLength(50);
            builder.Property(x => x.ValorLocacao);
            builder.Property(x => x.Status)
                .IsRequired(true)
                .HasMaxLength(30)
                .HasDefaultValue("Disponível");
        }
    }
}
