using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Domain.Entities;

/// <summary>
/// Entidade base do domínio representando um veículo da frota.
/// Aplica o padrão GRASP Information Expert ao concentrar as regras de validação
/// de capacidade, atribuição de rota e detecção de anomalias de telemetria.
/// </summary>
public abstract class Veiculo
{
    public Guid Id { get; }
    public string Placa { get; }
    public string Modelo { get; }
    public int Ano { get; }
    public double CapacidadeCargaKg { get; }
    public Rota? RotaAtual { get; private set; }
    public Coordenada? UltimaLocalizacao { get; private set; }
    public bool EmManutencao { get; private set; }
    public string? MotivoManutencao { get; private set; }

    public abstract string Categoria { get; }
    public abstract double VelocidadeMaximaPermitidaKmh { get; }
    public abstract double TemperaturaMaximaMotorC { get; }
    protected virtual double NivelCombustivelMinimoPercentual => 15.0;

    protected Veiculo(string placa, string modelo, int ano, double capacidadeCargaKg)
    {
        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("A placa do veículo é obrigatória.", nameof(placa));

        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("O modelo do veículo é obrigatório.", nameof(modelo));

        if (ano < 1980 || ano > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(ano), "Ano do veículo inválido.");

        if (capacidadeCargaKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidadeCargaKg), "Capacidade de carga deve ser positiva.");

        Id = Guid.NewGuid();
        Placa = placa.Trim().ToUpperInvariant();
        Modelo = modelo.Trim();
        Ano = ano;
        CapacidadeCargaKg = capacidadeCargaKg;
    }

    public virtual bool PodeTransportar(double pesoCargaKg)
    {
        if (pesoCargaKg < 0)
            throw new ArgumentOutOfRangeException(nameof(pesoCargaKg), "O peso da carga não pode ser negativo.");

        return !EmManutencao && pesoCargaKg <= CapacidadeCargaKg;
    }

    public void AtribuirRota(Rota rota)
    {
        ArgumentNullException.ThrowIfNull(rota);

        if (EmManutencao)
            throw new InvalidOperationException($"Veículo {Placa} está em manutenção e não pode receber rotas.");

        RotaAtual = rota;
    }

    public void RegistrarManutencao(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("Informe o motivo da manutenção.", nameof(motivo));

        EmManutencao = true;
        MotivoManutencao = motivo.Trim();
    }

    public void ConcluirManutencao()
    {
        EmManutencao = false;
        MotivoManutencao = null;
    }

    /// <summary>
    /// Avalia um pacote de telemetria segundo os limites operacionais desta categoria de veículo.
    /// </summary>
    public virtual IReadOnlyList<EventoAnomalia> AvaliarTelemetria(PacoteTelemetria pacote)
    {
        ArgumentNullException.ThrowIfNull(pacote);

        UltimaLocalizacao = pacote.Localizacao;
        var anomalias = new List<EventoAnomalia>();

        if (pacote.VelocidadeKmh > VelocidadeMaximaPermitidaKmh)
        {
            double excesso = pacote.VelocidadeKmh - VelocidadeMaximaPermitidaKmh;
            var severidade = excesso > 20 ? SeveridadeAnomalia.Critica : SeveridadeAnomalia.Alta;

            anomalias.Add(new EventoAnomalia(
                Placa,
                TipoAnomalia.ExcessoVelocidade,
                severidade,
                $"{Categoria} {Placa} atingiu {pacote.VelocidadeKmh:F1} km/h (limite: {VelocidadeMaximaPermitidaKmh:F1} km/h).",
                pacote.Timestamp,
                pacote.Localizacao));
        }

        if (pacote.TemperaturaMotorC > TemperaturaMaximaMotorC)
        {
            anomalias.Add(new EventoAnomalia(
                Placa,
                TipoAnomalia.SuperaquecimentoMotor,
                SeveridadeAnomalia.Critica,
                $"Superaquecimento detectado no motor de {Placa}: {pacote.TemperaturaMotorC:F1} °C (máx: {TemperaturaMaximaMotorC:F1} °C).",
                pacote.Timestamp,
                pacote.Localizacao));
        }

        if (pacote.NivelCombustivelPercentual < NivelCombustivelMinimoPercentual)
        {
            anomalias.Add(new EventoAnomalia(
                Placa,
                TipoAnomalia.CombustivelCritico,
                SeveridadeAnomalia.Media,
                $"Combustível baixo em {Placa}: {pacote.NivelCombustivelPercentual:F1}%.",
                pacote.Timestamp,
                pacote.Localizacao));
        }

        if (!string.IsNullOrWhiteSpace(pacote.CodigoFalhaObd))
        {
            anomalias.Add(new EventoAnomalia(
                Placa,
                TipoAnomalia.FalhaMecanicaObd,
                SeveridadeAnomalia.Alta,
                $"Código de falha OBD-II '{pacote.CodigoFalhaObd}' reportado pelo veículo {Placa}.",
                pacote.Timestamp,
                pacote.Localizacao));
        }

        return anomalias;
    }

    public override string ToString() =>
        $"[{Categoria}] {Placa} - {Modelo} ({Ano}) | Cap: {CapacidadeCargaKg:F0} kg | Manutenção: {(EmManutencao ? "Sim" : "Não")}";
}
