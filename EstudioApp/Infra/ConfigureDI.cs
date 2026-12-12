using EstudioApp.Cadastros;
using EstudioApp.Models;
using EstudioDomain;
using AutoMapper;
using EstudioRepository.Base;
using EstudioRepository.Context;
using EstudioService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace EstudioApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services { get; private set; } = new();
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        public static void Configure()
        {
            Services = new ServiceCollection();
            
            #region Banco de Dados Injeção de Dependência            
            var caminhoConfig = Path.Combine(AppContext.BaseDirectory, "Config", "ConfigDB.txt");
            var strCon = File.ReadAllText(caminhoConfig).Trim();
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<EstiloMusical>, BaseRepository<EstiloMusical>>();
            Services.AddScoped<IBaseRepository<Banda>, BaseRepository<Banda>>();
            Services.AddScoped<IBaseRepository<SalaEstudio>, BaseRepository<SalaEstudio>>();
            Services.AddScoped<IBaseRepository<Equipamento>, BaseRepository<Equipamento>>();
            Services.AddScoped<IBaseRepository<Reserva>, BaseRepository<Reserva>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<EstiloMusical>, BaseService<EstiloMusical>>();
            Services.AddScoped<IBaseService<Banda>, BaseService<Banda>>();
            Services.AddScoped<IBaseService<SalaEstudio>, BaseService<SalaEstudio>>();
            Services.AddScoped<IBaseService<Equipamento>, BaseService<Equipamento>>();
            Services.AddScoped<IBaseService<Reserva>, BaseService<Reserva>>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Cliente, ClienteViewModel>().ReverseMap();

                config.CreateMap<EstiloMusical, EstiloMusicalViewModel>().ReverseMap();

                config.CreateMap<Banda, BandaViewModel>()
                    .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.Cliente.Id))
                    .ForMember(dest => dest.ClienteNome, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ForMember(dest => dest.EstiloMusicalId, opt => opt.MapFrom(src => src.EstiloMusical.Id))
                    .ForMember(dest => dest.EstiloMusicalNome, opt => opt.MapFrom(src => src.EstiloMusical.Nome))
                    .ReverseMap();

                config.CreateMap<SalaEstudio, SalaEstudioViewModel>().ReverseMap();

                config.CreateMap<Equipamento, EquipamentoViewModel>().ReverseMap();

                config.CreateMap<Reserva, ReservaViewModel>()
                    .ForMember(dest => dest.BandaId, opt => opt.MapFrom(src => src.Banda.Id))
                    .ForMember(dest => dest.BandaNome, opt => opt.MapFrom(src => src.Banda.Nome))
                    .ForMember(dest => dest.SalaEstudioId, opt => opt.MapFrom(src => src.SalaEstudio.Id))
                    .ForMember(dest => dest.SalaEstudioNome, opt => opt.MapFrom(src => src.SalaEstudio.Nome))
                    .ReverseMap();

                config.CreateMap<ReservaEquipamento, ReservaEquipamentoViewModel>()
                    .ForMember(dest => dest.EquipamentoId, opt => opt.MapFrom(src => src.Equipamento.Id))
                    .ForMember(dest => dest.EquipamentoNome, opt => opt.MapFrom(src => src.Equipamento.Nome))
                    .ReverseMap();

            },NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());

            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroEstiloMusical>();
            Services.AddTransient<CadastroBanda>();
            Services.AddTransient<CadastroSalaEstudio>();
            Services.AddTransient<CadastroEquipamento>();
            Services.AddTransient<CadastroReserva>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
