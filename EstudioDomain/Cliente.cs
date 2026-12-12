using EstudioDomain.Base;

namespace EstudioDomain
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; set; }

        public string CPF { get; set; }

        public string Telefone { get; set; }

        public string Email { get; set; }
    }
}
