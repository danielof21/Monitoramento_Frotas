using SistemaMonitoramentoFrota.Domain.Entities;

namespace SistemaMonitoramentoFrota.Application.Ports.Outbound;

/// <summary>
/// Porta de saída para persistência de veículos da frota.
/// </summary>
public interface IVeiculoRepository
{
    void Salvar(Veiculo veiculo);
    Veiculo? BuscarPorPlaca(string placa);
    IReadOnlyList<Veiculo> ListarTodos();
    void Atualizar(Veiculo veiculo);
}
