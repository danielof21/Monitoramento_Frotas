namespace SistemaMonitoramentoFrota.Domain.Models;

public enum TipoAnomalia
{
    ExcessoVelocidade,
    SuperaquecimentoMotor,
    CombustivelCritico,
    FalhaMecanicaObd
}

public enum SeveridadeAnomalia
{
    Baixa,
    Media,
    Alta,
    Critica
}

/// <summary>
/// Evento de domínio gerado quando um pacote de telemetria viola regras operacionais do veículo.
/// </summary>
public sealed record EventoAnomalia(
    string PlacaVeiculo,
    TipoAnomalia Tipo,
    SeveridadeAnomalia Severidade,
    string Descricao,
    DateTimeOffset OcorridoEm,
    Coordenada Localizacao);
