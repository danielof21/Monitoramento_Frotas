using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Outbound;

/// <summary>
/// GoF Comportamental: Observer.
/// Permite que múltiplos interessados reajam ao processamento de telemetria sem acoplamento ao serviço monitor.
/// </summary>
public interface ITelemetriaObserver
{
    string NomeObserver { get; }
    void AoReceberTelemetria(Veiculo veiculo, PacoteTelemetria pacote, IReadOnlyList<EventoAnomalia> anomalias);
}
