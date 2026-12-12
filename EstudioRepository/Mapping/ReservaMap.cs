using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class ReservaMap : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {
            builder.ToTable("Reserva");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Data);
            builder.Property(x => x.HoraInicio);
            builder.Property(x => x.HoraFim);
            builder.HasOne(x => x.Banda)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.SalaEstudio)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.ValorTotal);
            builder.HasMany(x => x.ReservaEquipamentos).WithOne(x => x.Reserva).IsRequired(true).OnDelete(DeleteBehavior.Cascade);
            // Carrega Banda, Sala e os itens (equipamentos) junto com a Reserva
            builder.Navigation(x => x.Banda).AutoInclude();
            builder.Navigation(x => x.SalaEstudio).AutoInclude();
            builder.Navigation(x => x.ReservaEquipamentos).AutoInclude();
        }
    }
}
