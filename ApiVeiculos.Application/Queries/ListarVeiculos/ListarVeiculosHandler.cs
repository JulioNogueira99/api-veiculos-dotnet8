using ApiVeiculos.Domain.Entities;
using ApiVeiculos.Domain.Interfaces;
using MediatR;

namespace ApiVeiculos.Application.Queries.ListarVeiculos;

public class ListarVeiculosHandler : IRequestHandler<ListarVeiculosQuery, IEnumerable<Veiculo>>
{
    private readonly IVeiculoRepository _repository;

    public ListarVeiculosHandler(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Veiculo>> Handle(ListarVeiculosQuery request, CancellationToken cancellationToken)
    {
        return await _repository.ListarTodosAsync();
    }
}