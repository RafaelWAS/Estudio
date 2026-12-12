using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class SalaEstudioMap : IEntityTypeConfiguration<SalaEstudio>
    {
        public void Configure(EntityTypeBuilder<SalaEstudio> builder)
        {
            builder.ToTable("SalaEstudio");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.ValorHora);
            builder.Property(x => x.CapacidadeMusicos);
        }
    }
}
