using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Observers;

/// <summary>
/// Observer que notifica o painel do gestor sempre que uma anomalia é detectada.
/// </summary>
public sealed class AlertaGestorObserver : ITelemetriaObserver
{
    private readonly INotificacaoPort _notificacaoPort;

    public string NomeObserver => "AlertaGestorObserver";

    public AlertaGestorObserver(INotificacaoPort notificacaoPort)
    {
        _notificacaoPort = notificacaoPort ?? throw new ArgumentNullException(nameof(notificacaoPort));
    }

    public void AoReceberTelemetria(
        Veiculo veiculo,
        PacoteTelemetria pacote,
        IReadOnlyList<EventoAnomalia> anomalias)
    {
        foreach (EventoAnomalia anomalia in anomalias)
        {
            _notificacaoPort.EnviarAlerta(anomalia);
        }
    }
}
