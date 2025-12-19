using ApiVeiculos.Domain.Enums;
using MediatR;

namespace ApiVeiculos.Application.Commands.AdicionarVeiculo;

public class AdicionarVeiculoCommand : IRequest<Guid>
{
    public string Descricao { get; set; } = string.Empty;
    public Marca Marca { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string? Opcionais { get; set; }
    public decimal? Valor { get; set; }
}