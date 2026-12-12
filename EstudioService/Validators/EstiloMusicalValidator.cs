using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class EstiloMusicalValidator : AbstractValidator<EstiloMusical>
    {
        public EstiloMusicalValidator()
        {
            RuleFor(estilo => estilo.Nome)
                .NotEmpty().WithMessage("Estilo musical deve ser informado!")
                .NotNull().WithMessage("Estilo musical deve ser informado!")
                .Length(3, 50).WithMessage("Estilo musical deve conter entre 3 e 50 caracteres!");
        }
    }
}
