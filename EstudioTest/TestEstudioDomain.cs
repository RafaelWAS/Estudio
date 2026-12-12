using EstudioDomain;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EstudioTest
{
    [TestClass]
    public sealed class TestEstudioDomain
    {
        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions { WriteIndented = true, ReferenceHandler = ReferenceHandler.IgnoreCycles };
        }

        [TestMethod]
        public void TestEstiloMusical()
        {
            var estilo = new EstiloMusical { Id = 1, Nome = "Rock" };
            var estiloJson = JsonSerializer.Serialize(estilo, OptionsJson());
            Debug.WriteLine(estiloJson);
            Assert.IsNotNull(estiloJson);
        }

        [TestMethod]
        public void TestCliente()
        {
            var cliente = new Cliente { Id = 1, Nome = "Maria Souza", CPF = "123.456.789-09", Telefone = "(16) 99999-0000", Email = "maria@email.com" };
            var clienteJson = JsonSerializer.Serialize(cliente, OptionsJson());
            Debug.WriteLine(clienteJson);
            Assert.IsNotNull(clienteJson);
        }

        [TestMethod]
        public void TestBanda()
        {
            var cliente = new Cliente { Id = 1, Nome = "Maria Souza" };
            var estilo = new EstiloMusical { Id = 1, Nome = "Rock" };
            var banda = new Banda { Id = 1, Nome = "Os Cometas", AnoFormacao = 2019, Cliente = cliente, EstiloMusical = estilo };

            var bandaJson = JsonSerializer.Serialize(banda, OptionsJson());
            Debug.WriteLine(bandaJson);
            Assert.IsNotNull(bandaJson);
        }

        [TestMethod]
        public void TestReserva()
        {
            var sala = new SalaEstudio { Id = 1, Nome = "Sala A - Gravação", ValorHora = 120, CapacidadeMusicos = 6 };
            var microfone = new Equipamento { Id = 1, Nome = "Microfone condensador", Marca = "Neumann", ValorLocacao = 50, Status = "Disponível" };
            var reserva = new Reserva
            {
                Id = 1,
                Data = new DateTime(2026, 12, 10),
                HoraInicio = new TimeSpan(19, 0, 0),
                HoraFim = new TimeSpan(21, 0, 0),
                SalaEstudio = sala,
                ValorTotal = 290
            };
            reserva.ReservaEquipamentos.Add(new ReservaEquipamento { Reserva = reserva, Equipamento = microfone, Quantidade = 1, Subtotal = 50 });

            var reservaJson = JsonSerializer.Serialize(reserva, OptionsJson());
            Debug.WriteLine(reservaJson);
            Assert.IsNotNull(reservaJson);
        }
    }
}
