using MediatR;

namespace ApiVeiculos.Application.Commands.ExcluirVeiculo;

public record ExcluirVeiculoCommand(Guid Id) : IRequest<bool>;