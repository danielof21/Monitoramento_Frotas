using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Outbound;

/// <summary>
/// Porta de saída para envio de alertas e notificações de anomalias.
/// </summary>
public interface INotificacaoPort
{
    void EnviarAlerta(EventoAnomalia evento);
}
