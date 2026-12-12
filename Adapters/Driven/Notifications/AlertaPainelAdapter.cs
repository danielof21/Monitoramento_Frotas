using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Notifications;

/// <summary>
/// Adaptador de notificação que exibe alertas em tempo real no painel do gestor de frota.
/// </summary>
public sealed class AlertaPainelAdapter : INotificacaoPort
{
    public void EnviarAlerta(EventoAnomalia evento)
    {
        Console.WriteLine(
            $"  [PAINEL GESTOR] [{evento.Severidade}] {evento.PlacaVeiculo} ({evento.Tipo}): {evento.Descricao}");
    }
}
