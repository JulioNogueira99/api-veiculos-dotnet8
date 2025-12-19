using FluentValidation;

namespace ApiVeiculos.Application.Commands.AtualizarVeiculo;

public class AtualizarVeiculoValidator : AbstractValidator<AtualizarVeiculoCommand>
{
    public AtualizarVeiculoValidator()
    {
        RuleFor(v => v.Id).NotEmpty().WithMessage("O Id do veículo é obrigatório.");
        RuleFor(v => v.Descricao).NotEmpty().WithMessage("A descrição é obrigatória.");
        RuleFor(v => v.Marca).IsInEnum().WithMessage("Marca inválida.");
        RuleFor(v => v.Modelo).NotEmpty().WithMessage("O modelo é obrigatório.");
    }
}