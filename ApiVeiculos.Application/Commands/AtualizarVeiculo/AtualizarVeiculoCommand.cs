using ApiVeiculos.Domain.Enums;
using MediatR;

namespace ApiVeiculos.Application.Commands.AtualizarVeiculo;

public record AtualizarVeiculoCommand(
    Guid Id,
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor) : IRequest<bool>;