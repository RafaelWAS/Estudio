using EstudioDomain;
using EstudioRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace EstudioRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<EstiloMusical> EstiloMusical { get; set; }
        public DbSet<Banda> Banda { get; set; }
        public DbSet<SalaEstudio> SalaEstudio { get; set; }
        public DbSet<Equipamento> Equipamento { get; set; }
        public DbSet<Reserva> Reserva { get; set; }
        public DbSet<ReservaEquipamento> ReservaEquipamento { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<EstiloMusical>(new EstiloMusicalMap().Configure);
            modelBuilder.Entity<Banda>(new BandaMap().Configure);
            modelBuilder.Entity<SalaEstudio>(new SalaEstudioMap().Configure);
            modelBuilder.Entity<Equipamento>(new EquipamentoMap().Configure);
            modelBuilder.Entity<Reserva>(new ReservaMap().Configure);
            modelBuilder.Entity<ReservaEquipamento>(new ReservaEquipamentoMap().Configure);
        }
      
    }
}
