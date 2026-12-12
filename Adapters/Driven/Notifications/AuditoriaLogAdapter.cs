using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Notifications;

/// <summary>
/// Adaptador de notificação que registra eventos de anomalia em trilha de auditoria.
/// </summary>
public sealed class AuditoriaLogAdapter : INotificacaoPort
{
    public void EnviarAlerta(EventoAnomalia evento)
    {
        Console.WriteLine(
            $"  [AUDITORIA LOG] {evento.OcorridoEm:yyyy-MM-dd HH:mm:ss} UTC | Placa={evento.PlacaVeiculo} | Tipo={evento.Tipo} | Local={evento.Localizacao}");
    }
}
