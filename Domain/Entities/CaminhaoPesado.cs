namespace SistemaMonitoramentoFrota.Domain.Entities;

/// <summary>
/// Caminhão pesado para transporte de grandes cargas com limites rigorosos de velocidade.
/// </summary>
public sealed class CaminhaoPesado : Veiculo
{
    public CaminhaoPesado(string placa, string modelo, int ano, double capacidadeCargaKg)
        : base(placa, modelo, ano, capacidadeCargaKg)
    {
    }

    public override string Categoria => "Caminhão Pesado";
    public override double VelocidadeMaximaPermitidaKmh => 80.0;
    public override double TemperaturaMaximaMotorC => 105.0;
    protected override double NivelCombustivelMinimoPercentual => 20.0;
}
