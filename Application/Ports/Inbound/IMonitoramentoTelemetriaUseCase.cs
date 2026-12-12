using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Inbound;

/// <summary>
/// Porta de entrada (Inbound Port) para processamento de telemetria bruta recebida dos veículos.
/// </summary>
public interface IMonitoramentoTelemetriaUseCase
{
    IReadOnlyList<EventoAnomalia> ProcessarPayloadBruto(string payloadBruto);
}
