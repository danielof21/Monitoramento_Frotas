using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Factories;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Inbound;

/// <summary>
/// Porta de entrada (Inbound Port) para casos de uso de gestão de frota e roteirização.
/// </summary>
public interface IGestaoFrotaUseCase
{
    Veiculo CadastrarVeiculo(TipoVeiculo tipo, string placa, string modelo, int ano, double capacidadeCargaKg);
    Rota CalcularEAtribuirRota(string placa, Coordenada origem, Coordenada destino, double pesoCargaKg);
    Veiculo? ObterVeiculoPorPlaca(string placa);
    IReadOnlyList<Veiculo> ListarFrota();
}
