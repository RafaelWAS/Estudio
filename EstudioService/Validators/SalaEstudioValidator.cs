using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class SalaEstudioValidator : AbstractValidator<SalaEstudio>
    {
        public SalaEstudioValidator()
        {
            RuleFor(s => s.Nome)
                .NotEmpty().WithMessage("Nome da sala deve ser informado!")
                .NotNull().WithMessage("Nome da sala deve ser informado!")
                .Length(3, 100).WithMessage("Nome da sala deve conter entre 3 e 100 caracteres!");
            RuleFor(s => s.ValorHora)
                .GreaterThan(0).WithMessage("Valor por hora deve ser maior que 0!");
            RuleFor(s => s.CapacidadeMusicos)
                .GreaterThan(0).WithMessage("Capacidade de músicos deve ser maior que 0!");
        }
    }
}
