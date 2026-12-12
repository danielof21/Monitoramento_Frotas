namespace SistemaMonitoramentoFrota.Domain.Models;

/// <summary>
/// Pacote normalizado de telemetria recebido dos dispositivos embarcados.
/// </summary>
public sealed record PacoteTelemetria(
    string Placa,
    DateTimeOffset Timestamp,
    Coordenada Localizacao,
    double VelocidadeKmh,
    double TemperaturaMotorC,
    double NivelCombustivelPercentual,
    string ProtocoloOrigem,
    string? CodigoFalhaObd = null);
