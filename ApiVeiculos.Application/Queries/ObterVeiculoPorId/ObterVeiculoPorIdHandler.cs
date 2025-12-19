using ApiVeiculos.Domain.Entities;
using ApiVeiculos.Domain.Interfaces;
using MediatR;

namespace ApiVeiculos.Application.Queries.ObterVeiculoPorId;

public class ObterVeiculoPorIdHandler : IRequestHandler<ObterVeiculoPorIdQuery, Veiculo?>
{
    private readonly IVeiculoRepository _repository;

    public ObterVeiculoPorIdHandler(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Veiculo?> Handle(ObterVeiculoPorIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.ObterPorIdAsync(request.Id);
    }
}