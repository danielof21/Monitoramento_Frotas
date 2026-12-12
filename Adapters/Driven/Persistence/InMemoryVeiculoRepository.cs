using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Persistence;

/// <summary>
/// Repositório em memória para armazenamento de veículos da frota.
/// </summary>
public sealed class InMemoryVeiculoRepository : IVeiculoRepository
{
    private readonly Dictionary<string, Veiculo> _veiculos = new(StringComparer.OrdinalIgnoreCase);

    public void Salvar(Veiculo veiculo)
    {
        ArgumentNullException.ThrowIfNull(veiculo);
        _veiculos[veiculo.Placa] = veiculo;
    }

    public Veiculo? BuscarPorPlaca(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa))
            return null;

        _veiculos.TryGetValue(placa.Trim().ToUpperInvariant(), out Veiculo? veiculo);
        return veiculo;
    }

    public IReadOnlyList<Veiculo> ListarTodos() => _veiculos.Values.ToList();

    public void Atualizar(Veiculo veiculo)
    {
        ArgumentNullException.ThrowIfNull(veiculo);
        if (!_veiculos.ContainsKey(veiculo.Placa))
            throw new KeyNotFoundException($"Veículo {veiculo.Placa} não encontrado para atualização.");

        _veiculos[veiculo.Placa] = veiculo;
    }
}
