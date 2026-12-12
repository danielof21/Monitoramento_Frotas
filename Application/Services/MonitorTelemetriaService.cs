using SistemaMonitoramentoFrota.Application.Ports.Inbound;
using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Services;

/// <summary>
/// Serviço de aplicação para monitoramento de telemetria em tempo real.
/// Atua como Subject/Publisher no padrão GoF Observer.
/// </summary>
public sealed class MonitorTelemetriaService : IMonitoramentoTelemetriaUseCase
{
    private readonly IReadOnlyList<ITelemetriaDecoderPort> _decoders;
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly List<ITelemetriaObserver> _observers = new();

    public MonitorTelemetriaService(
        IEnumerable<ITelemetriaDecoderPort> decoders,
        IVeiculoRepository veiculoRepository,
        IEnumerable<ITelemetriaObserver>? observers = null)
    {
        _decoders = decoders?.ToList() ?? throw new ArgumentNullException(nameof(decoders));
        _veiculoRepository = veiculoRepository ?? throw new ArgumentNullException(nameof(veiculoRepository));

        if (observers is not null)
        {
            foreach (var observer in observers)
            {
                RegistrarObserver(observer);
            }
        }
    }

    public void RegistrarObserver(ITelemetriaObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void RemoverObserver(ITelemetriaObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Remove(observer);
    }

    public IReadOnlyList<EventoAnomalia> ProcessarPayloadBruto(string payloadBruto)
    {
        if (string.IsNullOrWhiteSpace(payloadBruto))
            throw new ArgumentException("Payload de telemetria não pode ser vazio.", nameof(payloadBruto));

        ITelemetriaDecoderPort decoder = _decoders.FirstOrDefault(d => d.SuportaProtocolo(payloadBruto))
            ?? throw new NotSupportedException($"Nenhum decoder suporta o protocolo do payload: '{payloadBruto}'.");

        PacoteTelemetria pacote = decoder.Decodificar(payloadBruto);

        Veiculo veiculo = _veiculoRepository.BuscarPorPlaca(pacote.Placa)
            ?? throw new KeyNotFoundException($"Veículo com placa '{pacote.Placa}' não cadastrado na frota.");

        IReadOnlyList<EventoAnomalia> anomalias = veiculo.AvaliarTelemetria(pacote);
        _veiculoRepository.Atualizar(veiculo);

        NotificarObservers(veiculo, pacote, anomalias);

        return anomalias;
    }

    private void NotificarObservers(
        Veiculo veiculo,
        PacoteTelemetria pacote,
        IReadOnlyList<EventoAnomalia> anomalias)
    {
        foreach (ITelemetriaObserver observer in _observers)
        {
            observer.AoReceberTelemetria(veiculo, pacote, anomalias);
        }
    }
}
