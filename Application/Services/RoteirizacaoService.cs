using SistemaMonitoramentoFrota.Application.Ports.Inbound;
using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Entities;
using SistemaMonitoramentoFrota.Domain.Factories;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Services;

/// <summary>
/// Serviço de aplicação responsável pelo cadastro de veículos e cálculo/atribuição de rotas.
/// </summary>
public sealed class RoteirizacaoService : IGestaoFrotaUseCase
{
    private readonly IVeiculoRepository _veiculoRepository;
    private readonly IRoteirizadorPort _roteirizador;

    public RoteirizacaoService(IVeiculoRepository veiculoRepository, IRoteirizadorPort roteirizador)
    {
        _veiculoRepository = veiculoRepository ?? throw new ArgumentNullException(nameof(veiculoRepository));
        _roteirizador = roteirizador ?? throw new ArgumentNullException(nameof(roteirizador));
    }

    public Veiculo CadastrarVeiculo(
        TipoVeiculo tipo,
        string placa,
        string modelo,
        int ano,
        double capacidadeCargaKg)
    {
        string placaNormalizada = placa.Trim().ToUpperInvariant();
        if (_veiculoRepository.BuscarPorPlaca(placaNormalizada) is not null)
            throw new InvalidOperationException($"Já existe um veículo cadastrado com a placa {placaNormalizada}.");

        Veiculo veiculo = VeiculoFactory.CriarPorTipo(tipo, placaNormalizada, modelo, ano, capacidadeCargaKg);
        _veiculoRepository.Salvar(veiculo);
        return veiculo;
    }

    public Rota CalcularEAtribuirRota(
        string placa,
        Coordenada origem,
        Coordenada destino,
        double pesoCargaKg)
    {
        Veiculo veiculo = _veiculoRepository.BuscarPorPlaca(placa)
            ?? throw new KeyNotFoundException($"Veículo com placa '{placa}' não encontrado.");

        if (!veiculo.PodeTransportar(pesoCargaKg))
        {
            throw new InvalidOperationException(
                $"Veículo {veiculo.Placa} ({veiculo.Categoria}) não pode transportar {pesoCargaKg:F0} kg " +
                $"(capacidade máxima: {veiculo.CapacidadeCargaKg:F0} kg, em manutenção: {veiculo.EmManutencao}).");
        }

        Rota rota = _roteirizador.CalcularRota(origem, destino, veiculo.Categoria);
        veiculo.AtribuirRota(rota);
        _veiculoRepository.Atualizar(veiculo);

        return rota;
    }

    public Veiculo? ObterVeiculoPorPlaca(string placa) => _veiculoRepository.BuscarPorPlaca(placa);

    public IReadOnlyList<Veiculo> ListarFrota() => _veiculoRepository.ListarTodos();
}
