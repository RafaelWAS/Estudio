using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class BandaValidator : AbstractValidator<Banda>
    {
        public BandaValidator()
        {
            RuleFor(banda => banda.Nome)
               .NotEmpty().WithMessage("Nome da banda deve ser informado!")
               .NotNull().WithMessage("Nome da banda deve ser informado!")
               .Length(2, 100).WithMessage("Nome da banda deve conter entre 2 e 100 caracteres!");
            RuleFor(banda => banda.AnoFormacao)
               .InclusiveBetween(1900, DateTime.Now.Year)
               .WithMessage($"Ano de formação deve estar entre 1900 e {DateTime.Now.Year}!");
            RuleFor(banda => banda.Cliente)
               .NotNull().WithMessage("Cliente responsável deve ser informado!");
            RuleFor(banda => banda.EstiloMusical)
               .NotNull().WithMessage("Estilo musical deve ser informado!");
        }
    }
}
