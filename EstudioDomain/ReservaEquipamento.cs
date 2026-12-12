using EstudioDomain.Base;

namespace EstudioDomain
{
    public class ReservaEquipamento : BaseEntity
    {
        public Reserva Reserva { get; set; }

        public Equipamento Equipamento { get; set; }

        public int Quantidade { get; set; }

        public decimal Subtotal { get; set; }
    }
}
