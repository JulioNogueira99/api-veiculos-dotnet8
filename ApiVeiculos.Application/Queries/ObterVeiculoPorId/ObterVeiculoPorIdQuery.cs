using ApiVeiculos.Domain.Entities;
using MediatR;

namespace ApiVeiculos.Application.Queries.ObterVeiculoPorId;

public record ObterVeiculoPorIdQuery(Guid Id) : IRequest<Veiculo?>;