using FluentValidation;

namespace ApiVeiculos.Application.Commands.AdicionarVeiculo;

public class AdicionarVeiculoValidator : AbstractValidator<AdicionarVeiculoCommand>
{
    public AdicionarVeiculoValidator()
    {
        RuleFor(v => v.Descricao)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(200).WithMessage("A descrição deve ter no máximo 200 caracteres.");

        RuleFor(v => v.Marca)
            .IsInEnum().WithMessage("A marca informada é inválida.");

        RuleFor(v => v.Modelo)
            .NotEmpty().WithMessage("O modelo é obrigatório.");
    }
}