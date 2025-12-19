using ApiVeiculos.Application.Commands.AdicionarVeiculo;
using ApiVeiculos.Application.Commands.AtualizarVeiculo;
using ApiVeiculos.Application.Commands.ExcluirVeiculo;
using ApiVeiculos.Application.Queries.ListarVeiculos;
using ApiVeiculos.Application.Queries.ObterVeiculoPorId;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ApiVeiculos.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IMediator _mediator;

    public VeiculosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar([FromBody] AdicionarVeiculoCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(ObterPorId), new { id }, command);
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var veiculos = await _mediator.Send(new ListarVeiculosQuery());
        return Ok(veiculos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var veiculo = await _mediator.Send(new ObterVeiculoPorIdQuery(id));
        return veiculo != null ? Ok(veiculo) : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarVeiculoCommand command)
    {
        if (id != command.Id) return BadRequest("ID do corpo não coincide com o da URL.");

        var sucesso = await _mediator.Send(command);
        return sucesso ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var sucesso = await _mediator.Send(new ExcluirVeiculoCommand(id));
        return sucesso ? NoContent() : NotFound();
    }
}