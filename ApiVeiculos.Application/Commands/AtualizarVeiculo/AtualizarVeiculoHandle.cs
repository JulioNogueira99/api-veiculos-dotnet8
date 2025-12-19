using ApiVeiculos.Domain.Interfaces;
using MediatR;

namespace ApiVeiculos.Application.Commands.AtualizarVeiculo;

public class AtualizarVeiculoHandler : IRequestHandler<AtualizarVeiculoCommand, bool>
{
    private readonly IVeiculoRepository _repository;

    public AtualizarVeiculoHandler(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(AtualizarVeiculoCommand request, CancellationToken cancellationToken)
    {
        var veiculo = await _repository.ObterPorIdAsync(request.Id);

        if (veiculo == null) return false;

        veiculo.Atualizar(
            request.Descricao,
            request.Marca,
            request.Modelo,
            request.Opcionais,
            request.Valor
        );

        await _repository.AtualizarAsync(veiculo);
        return true;
    }
}