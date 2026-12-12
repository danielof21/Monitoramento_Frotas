using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Outbound;

/// <summary>
/// GRASP Protected Variations: abstrai provedores externos de roteirização (OSRM, Google Maps, etc.).
/// </summary>
public interface IRoteirizadorPort
{
    Rota CalcularRota(Coordenada origem, Coordenada destino, string categoriaVeiculo);
}
