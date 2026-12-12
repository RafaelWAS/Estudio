using EstudioDomain.Base;

namespace EstudioDomain
{
    public class SalaEstudio : BaseEntity
    {
        // Ex.: "Sala A - Gravação", "Sala B - Ensaio"
        public string Nome { get; set; }

        public decimal ValorHora { get; set; }

        public int CapacidadeMusicos { get; set; }
    }
}
