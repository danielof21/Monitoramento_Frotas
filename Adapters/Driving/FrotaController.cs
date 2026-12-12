using SistemaMonitoramentoFrota.Application.Ports.Inbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Factories;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driving;

/// <summary>
/// GRASP Controller: adapta requisições de entrada (simulando endpoints REST)
/// para a porta de entrada IGestaoFrotaUseCase.
/// </summary>
public sealed class FrotaController
{
    private readonly IGestaoFrotaUseCase _gestaoFrotaUseCase;

    public FrotaController(IGestaoFrotaUseCase gestaoFrotaUseCase)
    {
        _gestaoFrotaUseCase = gestaoFrotaUseCase ?? throw new ArgumentNullException(nameof(gestaoFrotaUseCase));
    }

    public Veiculo? PostCadastrarVeiculo(
        TipoVeiculo tipo,
        string placa,
        string modelo,
        int ano,
        double capacidadeCargaKg)
    {
        Console.WriteLine($"[HTTP POST /api/frota/veiculos] Cadastrando {tipo} ({placa})...");
        try
        {
            Veiculo veiculo = _gestaoFrotaUseCase.CadastrarVeiculo(tipo, placa, modelo, ano, capacidadeCargaKg);
            Console.WriteLine($"  -> 201 Created: {veiculo}");
            return veiculo;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  -> 400 Bad Request: {ex.Message}");
            return null;
        }
    }

    public Rota? PostAtribuirRota(string placa, Coordenada origem, Coordenada destino, double pesoCargaKg)
    {
        Console.WriteLine($"[HTTP POST /api/frota/veiculos/{placa}/rotas] Carga: {pesoCargaKg:F0} kg | {origem} -> {destino}");
        try
        {
            Rota rota = _gestaoFrotaUseCase.CalcularEAtribuirRota(placa, origem, destino, pesoCargaKg);
            Console.WriteLine($"  -> 200 OK: Rota atribuída | Distância: {rota.DistanciaKm:F2} km | Tempo est.: {rota.TempoEstimado:hh\\:mm}");
            return rota;
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"  -> 404 Not Found: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  -> 400 Bad Request: {ex.Message}");
            return null;
        }
    }

    public void GetFrota()
    {
        Console.WriteLine("[HTTP GET /api/frota/veiculos]");
        IReadOnlyList<Veiculo> frota = _gestaoFrotaUseCase.ListarFrota();
        Console.WriteLine($"  -> 200 OK ({frota.Count} veículos):");
        foreach (Veiculo veiculo in frota)
        {
            string rotaInfo = veiculo.RotaAtual is not null
                ? $"Rota ativa ({veiculo.RotaAtual.DistanciaKm:F1} km)"
                : "Sem rota";
            Console.WriteLine($"     * {veiculo} | {rotaInfo}");
        }
    }
}
