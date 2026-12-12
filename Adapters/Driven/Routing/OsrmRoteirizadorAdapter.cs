using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Routing;

/// <summary>
/// Adaptador de saída simulando integração com o motor de roteirização OSRM.
/// </summary>
public sealed class OsrmRoteirizadorAdapter : IRoteirizadorPort
{
    public Rota CalcularRota(Coordenada origem, Coordenada destino, string categoriaVeiculo)
    {
        double distanciaLinhaRetaKm = origem.CalcularDistanciaKm(destino);
        // Fator de sinuosidade rodoviária simulado (1.25x a distância geodésica)
        double distanciaRodoviariaKm = Math.Round(distanciaLinhaRetaKm * 1.25, 2);

        double velocidadeMediaKmh = categoriaVeiculo switch
        {
            "Caminhão Pesado" => 65.0,
            "Utilitário" => 75.0,
            _ => 85.0
        };

        double horasEstimadas = distanciaRodoviariaKm / velocidadeMediaKmh;
        TimeSpan tempoEstimado = TimeSpan.FromHours(horasEstimadas);

        var pontoMedio = new Coordenada(
            Math.Round((origem.Latitude + destino.Latitude) / 2.0, 4),
            Math.Round((origem.Longitude + destino.Longitude) / 2.0, 4));

        return new Rota(
            Origem: origem,
            Destino: destino,
            DistanciaKm: distanciaRodoviariaKm,
            TempoEstimado: tempoEstimado,
            PontosIntermediarios: new[] { origem, pontoMedio, destino });
    }
}
