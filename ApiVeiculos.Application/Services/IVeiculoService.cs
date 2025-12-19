using ApiVeiculos.Application.Commands.AdicionarVeiculo;
using ApiVeiculos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiVeiculos.Application.Services
{
    public interface IVeiculoService
    {
        Task<Guid> AdicionarAsync(AdicionarVeiculoCommand command);
        Task<IEnumerable<Veiculo>> ListarTodosAsync();
        Task<Veiculo?> ObterPorIdAsync(Guid id);
    }
}
