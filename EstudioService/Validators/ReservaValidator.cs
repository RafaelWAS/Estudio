using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class ReservaValidator : AbstractValidator<Reserva>
    {
        public ReservaValidator()
        {
            RuleFor(r => r.Banda)
                .NotNull().WithMessage("Banda deve ser informada!");

            RuleFor(r => r.SalaEstudio)
                .NotNull().WithMessage("Sala do estúdio deve ser informada!");

            RuleFor(r => r.Data)
                .Must(d => d.Date >= DateTime.Today)
                .WithMessage("Data da reserva não pode ser passada!");

            RuleFor(r => r.HoraFim)
                .GreaterThan(r => r.HoraInicio)
                .WithMessage("Hora final deve ser maior que a hora inicial!");

            // Os equipamentos são opcionais (pode-se reservar apenas a sala)
            RuleFor(r => r.ReservaEquipamentos)
                .NotNull().WithMessage("Itens da reserva devem ser informados!")
                .ForEach(item => item.SetValidator(new ReservaEquipamentoValidator()));

            RuleFor(r => r.ValorTotal)
                .GreaterThan(0).WithMessage("Valor total deve ser maior que 0!");
        }
    }
}
