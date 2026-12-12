using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class BandaMap : IEntityTypeConfiguration<Banda>
    {
        public void Configure(EntityTypeBuilder<Banda> builder)
        {
            builder.ToTable("Banda");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .IsRequired(true)
                .HasMaxLength(100);
            builder.Property(x => x.AnoFormacao);
            builder.HasOne(x => x.Cliente) // cliente responsável pela banda
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.EstiloMusical) // relacionamento com estilo musical
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            // Carrega Cliente e EstiloMusical junto com a Banda (sem precisar de Include em cada consulta)
            builder.Navigation(x => x.Cliente).AutoInclude();
            builder.Navigation(x => x.EstiloMusical).AutoInclude();
        }
    }
}
