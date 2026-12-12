using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Notifications;

/// <summary>
/// Adaptador de notificação que abre ordens de serviço automáticas na oficina.
/// </summary>
public sealed class ManutencaoAutoAdapter : INotificacaoPort
{
    public void EnviarAlerta(EventoAnomalia evento)
    {
        Console.WriteLine(
            $"  [OFICINA AUTO] Ordem de serviço gerada para {evento.PlacaVeiculo} | Motivo: {evento.Tipo} ({evento.Descricao})");
    }
}
