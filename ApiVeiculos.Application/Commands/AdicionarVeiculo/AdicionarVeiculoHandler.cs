using ApiVeiculos.Domain.Entities;
using ApiVeiculos.Domain.Interfaces;
using MediatR;

namespace ApiVeiculos.Application.Commands.AdicionarVeiculo;

public class AdicionarVeiculoHandler : IRequestHandler<AdicionarVeiculoCommand, Guid>
{
    private readonly IVeiculoRepository _repository;

    public AdicionarVeiculoHandler(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(AdicionarVeiculoCommand request, CancellationToken cancellationToken)
    {
        var veiculo = new Veiculo(request.Descricao, request.Marca, request.Modelo, request.Opcionais, request.Valor);

        await _repository.AdicionarAsync(veiculo);
        return veiculo.Id;
    }
}