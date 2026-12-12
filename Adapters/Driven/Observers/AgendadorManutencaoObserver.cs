using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Observers;

/// <summary>
/// Observer que agenda manutenção automática quando há superaquecimento ou falha mecânica OBD-II.
/// </summary>
public sealed class AgendadorManutencaoObserver : ITelemetriaObserver
{
    private readonly INotificacaoPort _manutencaoPort;

    public string NomeObserver => "AgendadorManutencaoObserver";

    public AgendadorManutencaoObserver(INotificacaoPort manutencaoPort)
    {
        _manutencaoPort = manutencaoPort ?? throw new ArgumentNullException(nameof(manutencaoPort));
    }

    public void AoReceberTelemetria(
        Veiculo veiculo,
        PacoteTelemetria pacote,
        IReadOnlyList<EventoAnomalia> anomalias)
    {
        var anomaliasCriticasMecanicas = anomalias.Where(a =>
            a.Tipo is TipoAnomalia.SuperaquecimentoMotor or TipoAnomalia.FalhaMecanicaObd);

        foreach (EventoAnomalia anomalia in anomaliasCriticasMecanicas)
        {
            if (!veiculo.EmManutencao)
            {
                veiculo.RegistrarManutencao(anomalia.Descricao);
            }

            _manutencaoPort.EnviarAlerta(anomalia);
        }
    }
}
