using EstudioDomain;
using FluentValidation;

namespace EstudioService.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(cliente => cliente.Nome)
               .NotEmpty().WithMessage("Nome deve ser informado!")
               .NotNull().WithMessage("Nome deve ser informado!")
               .Length(3, 100).WithMessage("Nome deve conter entre 3 e 100 caracteres!");
            RuleFor(cliente => cliente.CPF)
               .NotEmpty().WithMessage("CPF deve ser informado!")
               .NotNull().WithMessage("CPF deve ser informado!")
               .Must(SomenteDigitos(11)).WithMessage("CPF deve conter 11 dígitos!");
            RuleFor(cliente => cliente.Telefone)
               .NotEmpty().WithMessage("Telefone deve ser informado!")
               .NotNull().WithMessage("Telefone deve ser informado!")
               .Must(telefone => SomenteDigitos(10)(telefone) || SomenteDigitos(11)(telefone))
               .WithMessage("Telefone deve conter 10 ou 11 dígitos (com DDD)!");
            RuleFor(cliente => cliente.Email)
               .NotEmpty().WithMessage("E-mail deve ser informado!")
               .NotNull().WithMessage("E-mail deve ser informado!")
               .EmailAddress().WithMessage("E-mail inválido!")
               .MaximumLength(100).WithMessage("E-mail deve conter no máximo 100 caracteres!");
        }

        // Conta apenas os dígitos (ignora pontos, traços, parênteses e espaços da máscara)
        private static Func<string, bool> SomenteDigitos(int quantidade)
        {
            return texto => texto is not null && texto.Count(char.IsDigit) == quantidade;
        }
    }
}
