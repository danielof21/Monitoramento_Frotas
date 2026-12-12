namespace SistemaMonitoramentoFrota.Domain.Models;

/// <summary>
/// Representa uma rota planejada para um veículo da frota.
/// </summary>
public sealed record Rota(
    Coordenada Origem,
    Coordenada Destino,
    double DistanciaKm,
    TimeSpan TempoEstimado,
    IReadOnlyList<Coordenada> PontosIntermediarios);
