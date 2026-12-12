namespace SistemaMonitoramentoFrota.Domain.Entities;

/// <summary>
/// Veículo utilitário (vans, furgões, picapes) para entregas urbanas e regionais.
/// </summary>
public sealed class Utilitario : Veiculo
{
    public Utilitario(string placa, string modelo, int ano, double capacidadeCargaKg)
        : base(placa, modelo, ano, capacidadeCargaKg)
    {
    }

    public override string Categoria => "Utilitário";
    public override double VelocidadeMaximaPermitidaKmh => 100.0;
    public override double TemperaturaMaximaMotorC => 100.0;
}
