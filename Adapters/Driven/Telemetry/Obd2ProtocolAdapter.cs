using System.Globalization;
using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Adapters.Driven.Telemetry;

/// <summary>
/// GoF Estrutural: Adapter.
/// Converte mensagens de módulos OBD-II delimitadas por '|='
/// para o modelo canônico PacoteTelemetria do domínio.
/// Formato esperado: OBD2|=PLACA|=LAT|=LON|=VELOCIDADE|=TEMP_MOTOR|=COMBUSTIVEL|=CODIGO_DTC
/// </summary>
public sealed class Obd2ProtocolAdapter : ITelemetriaDecoderPort
{
    public bool SuportaProtocolo(string payloadBruto) =>
        !string.IsNullOrWhiteSpace(payloadBruto) &&
        payloadBruto.StartsWith("OBD2|=", StringComparison.OrdinalIgnoreCase);

    public PacoteTelemetria Decodificar(string payloadBruto)
    {
        string[] partes = payloadBruto.Split("|=", StringSplitOptions.TrimEntries);
        if (partes.Length < 7)
            throw new FormatException($"Payload OBD-II inválido: '{payloadBruto}'. Esperado ao menos 7 campos separados por '|='.");

        string placa = partes[1].ToUpperInvariant();
        double latitude = double.Parse(partes[2], CultureInfo.InvariantCulture);
        double longitude = double.Parse(partes[3], CultureInfo.InvariantCulture);
        double velocidade = double.Parse(partes[4], CultureInfo.InvariantCulture);
        double temperatura = double.Parse(partes[5], CultureInfo.InvariantCulture);
        double combustivel = double.Parse(partes[6], CultureInfo.InvariantCulture);
        string? codigoFalha = partes.Length >= 8 && !string.IsNullOrWhiteSpace(partes[7]) && partes[7] != "NONE"
            ? partes[7].ToUpperInvariant()
            : null;

        return new PacoteTelemetria(
            Placa: placa,
            Timestamp: DateTimeOffset.UtcNow,
            Localizacao: new Coordenada(latitude, longitude),
            VelocidadeKmh: velocidade,
            TemperaturaMotorC: temperatura,
            NivelCombustivelPercentual: combustivel,
            ProtocoloOrigem: "OBD-II",
            CodigoFalhaObd: codigoFalha);
    }
}
