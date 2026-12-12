using EstudioDomain.Base;

namespace EstudioDomain
{
    public class Reserva : BaseEntity
    {
        public DateTime Data { get; set; }

        public TimeSpan HoraInicio { get; set; }

        public TimeSpan HoraFim { get; set; }

        public Banda Banda { get; set; }

        public SalaEstudio SalaEstudio { get; set; }

        public List<ReservaEquipamento> ReservaEquipamentos { get; set; } = new List<ReservaEquipamento>();

        public decimal ValorTotal { get; set; }
    }
}
