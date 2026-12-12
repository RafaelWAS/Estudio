using EstudioDomain;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EstudioTest
{
    [TestClass]
    public class TestEstudioRepository {
        public partial class MyDBContext : DbContext {
            public DbSet<Cliente> Cliente { get; set; }
            public DbSet<EstiloMusical> EstiloMusical { get; set; }
            public DbSet<Banda> Banda { get; set; }
            public DbSet<SalaEstudio> SalaEstudio { get; set; }
            public DbSet<Equipamento> Equipamento { get; set; }
            public DbSet<Reserva> Reserva { get; set; }
            public DbSet<ReservaEquipamento> ReservaEquipamento { get; set; }

            public MyDBContext() {
               Database.EnsureCreated(); 
            }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
                base.OnConfiguring(optionsBuilder);
                var server = "localhost";
                var port = "5432";
                var username = "postgres";
                var password = "ifsp";
                var database = "EstudioDB";
                var conStr = $"Host={server};Port={port};Database={database};" +
                             $"Username={username};Password={password}";

                if (!optionsBuilder.IsConfigured){
                    optionsBuilder.UseNpgsql(conStr);
                }
            }
        }
        [TestMethod]
        public void CriarBanco() {
            using (var db = new MyDBContext())
            {
                Assert.IsNotNull(db);
            }
        }

        [TestMethod]
        public void InsertEstiloMusical()
        {
            using (var db = new MyDBContext())
            {
                db.EstiloMusical.Add(new EstiloMusical { Nome = "Rock" });
                db.EstiloMusical.Add(new EstiloMusical { Nome = "MPB" });
                db.EstiloMusical.Add(new EstiloMusical { Nome = "Jazz" });
                db.SaveChanges();                
            }
        }
        [TestMethod]
        public void ListarEstiloMusical()
        {
            using (var db = new MyDBContext())
            {
                foreach (var item in db.EstiloMusical)
                {
                    Console.WriteLine(JsonSerializer.Serialize(item));
                }
            }
        }

    }
}
