using EstudioDomain.Base;

namespace EstudioDomain
{
    public class Equipamento : BaseEntity
    {
        // Ex.: "Microfone condensador", "Cabeçote valvulado"
        public string Nome { get; set; }

        public string Marca { get; set; }

        // Valor de locação por sessão
        public decimal ValorLocacao { get; set; }

        // Ex.: "Disponível", "Em manutenção", "Indisponível"
        public string Status { get; set; }
    }
}
