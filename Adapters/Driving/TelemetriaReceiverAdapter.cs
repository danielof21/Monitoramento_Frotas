using SistemaMonitoramentoFrota.Application.Ports.Inbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driving;

/// <summary>
/// Adaptador de entrada (Driving Adapter) que simula a recepção de pacotes brutos
/// via socket TCP/UDP ou broker MQTT vindos dos veículos.
/// </summary>
public sealed class TelemetriaReceiverAdapter
{
    private readonly IMonitoramentoTelemetriaUseCase _monitoramentoUseCase;

    public TelemetriaReceiverAdapter(IMonitoramentoTelemetriaUseCase monitoramentoUseCase)
    {
        _monitoramentoUseCase = monitoramentoUseCase ?? throw new ArgumentNullException(nameof(monitoramentoUseCase));
    }

    public IReadOnlyList<EventoAnomalia> ReceberPacoteBruto(string canalOrigem, string payloadBruto)
    {
        Console.WriteLine($"\n[TELEMETRIA {canalOrigem}] Payload recebido: {payloadBruto}");
        try
        {
            return _monitoramentoUseCase.ProcessarPayloadBruto(payloadBruto);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [ERRO INGESTÃO] Falha ao processar payload: {ex.Message}");
            return Array.Empty<EventoAnomalia>();
        }
    }
}
