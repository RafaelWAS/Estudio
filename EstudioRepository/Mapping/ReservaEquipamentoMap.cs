using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstudioRepository.Mapping
{
    public class ReservaEquipamentoMap : IEntityTypeConfiguration<ReservaEquipamento>
    {
        public void Configure(EntityTypeBuilder<ReservaEquipamento> builder)
        {
            builder.ToTable("ReservaEquipamento");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Quantidade);
            builder.Property(x => x.Subtotal);
            builder.HasOne(x => x.Equipamento)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Reserva).WithMany(x => x.ReservaEquipamentos).IsRequired(true).OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(x => x.Equipamento).AutoInclude();
        }
    }
}
