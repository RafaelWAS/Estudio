using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class EquipamentoValidator : AbstractValidator<Equipamento>
    {
        public EquipamentoValidator()
        {
            RuleFor(e => e.Nome)
                .NotEmpty().WithMessage("Nome deve ser informado!")
                .NotNull().WithMessage("Nome deve ser informado!")
                .Length(3, 100).WithMessage("Nome deve conter entre 3 e 100 caracteres!");
            RuleFor(e => e.Marca)
                .NotEmpty().WithMessage("Marca deve ser informada!")
                .NotNull().WithMessage("Marca deve ser informada!")
                .Length(2, 50).WithMessage("Marca deve conter entre 2 e 50 caracteres!");
            RuleFor(e => e.ValorLocacao)
                .GreaterThanOrEqualTo(0).WithMessage("Valor de locação não pode ser negativo!");
            RuleFor(e => e.Status)
                .NotEmpty().WithMessage("Status deve ser informado!")
                .NotNull().WithMessage("Status deve ser informado!");
        }
    }
}
