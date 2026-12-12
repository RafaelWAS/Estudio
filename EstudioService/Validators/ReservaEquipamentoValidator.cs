using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class ReservaEquipamentoValidator : AbstractValidator<ReservaEquipamento>
    {
        public ReservaEquipamentoValidator()
        {
            RuleFor(i => i.Equipamento)
                .NotNull().WithMessage("Equipamento deve ser informado!");

            RuleFor(i => i.Quantidade)
                .GreaterThan(0).WithMessage("Quantidade deve ser maior que 0!");

            RuleFor(i => i.Subtotal)
                .GreaterThanOrEqualTo(0).WithMessage("Subtotal não pode ser negativo!");
        }
    }
}
