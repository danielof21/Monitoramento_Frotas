namespace SistemaMonitoramentoFrota.Domain.Entities;

/// <summary>
/// Carro leve utilizado para deslocamento de equipes técnicas e pequenas cargas.
/// </summary>
public sealed class CarroLeve : Veiculo
{
    public CarroLeve(string placa, string modelo, int ano, double capacidadeCargaKg)
        : base(placa, modelo, ano, capacidadeCargaKg)
    {
    }

    public override string Categoria => "Carro Leve";
    public override double VelocidadeMaximaPermitidaKmh => 110.0;
    public override double TemperaturaMaximaMotorC => 98.0;
}
