using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota.Application.Ports.Outbound;

/// <summary>
/// GRASP Protected Variations: isola o núcleo da aplicação contra variações
/// nos protocolos proprietários de rastreadores GPS e módulos OBD-II.
/// </summary>
public interface ITelemetriaDecoderPort
{
    bool SuportaProtocolo(string payloadBruto);
    PacoteTelemetria Decodificar(string payloadBruto);
}
