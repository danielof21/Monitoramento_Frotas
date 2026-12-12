using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Observers;

/// <summary>
/// Observer que audita todo pacote de telemetria recebido e eventuais anomalias.
/// </summary>
public sealed class AuditoriaTelemetriaObserver : ITelemetriaObserver
{
    private readonly INotificacaoPort _auditoriaPort;

    public string NomeObserver => "AuditoriaTelemetriaObserver";

    public AuditoriaTelemetriaObserver(INotificacaoPort auditoriaPort)
    {
        _auditoriaPort = auditoriaPort ?? throw new ArgumentNullException(nameof(auditoriaPort));
    }

    public void AoReceberTelemetria(
        Veiculo veiculo,
        PacoteTelemetria pacote,
        IReadOnlyList<EventoAnomalia> anomalias)
    {
        Console.WriteLine(
            $"  [AUDITORIA TELEMETRIA] {veiculo.Placa} ({pacote.ProtocoloOrigem}) | Pos={pacote.Localizacao} | Vel={pacote.VelocidadeKmh:F1} km/h | Temp={pacote.TemperaturaMotorC:F1} °C | Comb={pacote.NivelCombustivelPercentual:F1}%");

        foreach (EventoAnomalia anomalia in anomalias)
        {
            _auditoriaPort.EnviarAlerta(anomalia);
        }
    }
}
