using EstudioDomain;
using EstudioRepository.Base;
using EstudioService.Base;
using Microsoft.Extensions.DependencyInjection;
using EstudioRepository.Context;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EstudioService.Validators;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace EstudioTest
{
    [TestClass]
    public class TestEstudioService
    {
        private ServiceCollection services = new();

        public ServiceProvider ConfigureServices()
        {
            var conStr = $"Host=localhost;Port=5432;Database=EstudioDB;" +
                         $"Username=postgres;Password=ifsp"; 
            
            services = new ServiceCollection();
            services.AddDbContext<MyDBContext>(options =>options.UseNpgsql(conStr));
            services.AddScoped<IBaseRepository<EstiloMusical>, BaseRepository<EstiloMusical>>();
            services.AddScoped<IBaseService<EstiloMusical>, BaseService<EstiloMusical>>();
            services.AddSingleton(new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<EstiloMusical, EstiloMusical>();
            }, NullLoggerFactory.Instance).CreateMapper());

            return services.BuildServiceProvider();
        }

        [TestMethod]
        public void TestEstiloMusicalService()
        {
            var serviceProvider = ConfigureServices();
            var estiloService = serviceProvider.GetRequiredService<IBaseService<EstiloMusical>>();
            var estilo = new EstiloMusical { Nome = "Blues" };
            var result = estiloService.Create<EstiloMusical, EstiloMusical, EstiloMusicalValidator>(estilo);
            Console.WriteLine(JsonSerializer.Serialize(result));
        }

        [TestMethod]
        public void TestValidacaoClienteInvalido()
        {
            // Não acessa o banco: apenas confere as regras do validador
            var cliente = new Cliente { Nome = "Ma", CPF = "123", Telefone = "1", Email = "invalido" };
            var resultado = new ClienteValidator().Validate(cliente);
            Assert.IsFalse(resultado.IsValid);
        }

        [TestMethod]
        public void TestValidacaoReservaHoraInvalida()
        {
            var reserva = new Reserva
            {
                Data = DateTime.Today,
                HoraInicio = new TimeSpan(21, 0, 0),
                HoraFim = new TimeSpan(19, 0, 0),
                ValorTotal = 100
            };
            var resultado = new ReservaValidator().Validate(reserva);
            Assert.IsFalse(resultado.IsValid);
        }
    }

}
