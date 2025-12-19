using ApiVeiculos.Application.Commands.AdicionarVeiculo;
using ApiVeiculos.Application.Queries.ListarVeiculos;
using ApiVeiculos.Application.Queries.ObterVeiculoPorId;
using ApiVeiculos.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiVeiculos.Application.Services
{
    public class VeiculoService : IVeiculoService
    {
        private readonly IMediator _mediator;

        public VeiculoService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Guid> AdicionarAsync(AdicionarVeiculoCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<IEnumerable<Veiculo>> ListarTodosAsync()
        {
            return await _mediator.Send(new ListarVeiculosQuery());
        }

        public async Task<Veiculo?> ObterPorIdAsync(Guid id)
        {
            return await _mediator.Send(new ObterVeiculoPorIdQuery(id));
        }
    }
}
