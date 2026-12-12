using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class EstiloMusicalMap : IEntityTypeConfiguration<EstiloMusical>
    {
        public void Configure(EntityTypeBuilder<EstiloMusical> builder)
        {
            builder.ToTable("EstiloMusical");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(50);
        }
    }
}
