using SistemaMonitoramentoFrota.Domain.Entities;

namespace SistemaMonitoramentoFrota.Domain.Factories;

public enum TipoVeiculo
{
    CaminhaoPesado,
    Utilitario,
    CarroLeve
}

/// <summary>
/// GoF Criacional: Factory Method.
/// Define a interface de criação de veículos sem acoplar o cliente às classes concretas.
/// </summary>
public abstract class VeiculoFactory
{
    public abstract Veiculo CriarVeiculo(string placa, string modelo, int ano, double capacidadeCargaKg);

    public static Veiculo CriarPorTipo(
        TipoVeiculo tipo,
        string placa,
        string modelo,
        int ano,
        double capacidadeCargaKg)
    {
        VeiculoFactory factory = tipo switch
        {
            TipoVeiculo.CaminhaoPesado => new CaminhaoPesadoFactory(),
            TipoVeiculo.Utilitario => new UtilitarioFactory(),
            TipoVeiculo.CarroLeve => new CarroLeveFactory(),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo), $"Tipo de veículo não suportado: {tipo}")
        };

        return factory.CriarVeiculo(placa, modelo, ano, capacidadeCargaKg);
    }
}

public sealed class CaminhaoPesadoFactory : VeiculoFactory
{
    public override Veiculo CriarVeiculo(string placa, string modelo, int ano, double capacidadeCargaKg)
        => new CaminhaoPesado(placa, modelo, ano, capacidadeCargaKg);
}

public sealed class UtilitarioFactory : VeiculoFactory
{
    public override Veiculo CriarVeiculo(string placa, string modelo, int ano, double capacidadeCargaKg)
        => new Utilitario(placa, modelo, ano, capacidadeCargaKg);
}

public sealed class CarroLeveFactory : VeiculoFactory
{
    public override Veiculo CriarVeiculo(string placa, string modelo, int ano, double capacidadeCargaKg)
        => new CarroLeve(placa, modelo, ano, capacidadeCargaKg);
}
