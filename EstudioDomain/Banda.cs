using EstudioDomain.Base;

namespace EstudioDomain
{
    public class Banda : BaseEntity
    {
        public string Nome { get; set; }

        public int AnoFormacao { get; set; }

        public Cliente Cliente { get; set; }

        public EstiloMusical EstiloMusical { get; set; }
    }
}
