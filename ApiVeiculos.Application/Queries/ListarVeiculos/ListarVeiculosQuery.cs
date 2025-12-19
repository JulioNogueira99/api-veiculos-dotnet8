using ApiVeiculos.Domain.Entities;
using MediatR;

namespace ApiVeiculos.Application.Queries.ListarVeiculos;

public record ListarVeiculosQuery() : IRequest<IEnumerable<Veiculo>>;