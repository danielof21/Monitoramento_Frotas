using SistemaMonitoramentoFrota.Adapters.Driven.Notifications;
using SistemaMonitoramentoFrota.Adapters.Driven.Observers;
using SistemaMonitoramentoFrota.Adapters.Driven.Persistence;
using SistemaMonitoramentoFrota.Adapters.Driven.Routing;
using SistemaMonitoramentoFrota.Adapters.Driven.Telemetry;
using SistemaMonitoramentoFrota.Adapters.Driving;
using SistemaMonitoramentoFrota.Application.Ports.Inbound;
using SistemaMonitoramentoFrota.Application.Ports.Outbound;
using SistemaMonitoramentoFrota.Application.Services;
using SistemaMonitoramentoFrota.Domain.Factories;
using SistemaMonitoramentoFrota.Domain.Models;

namespace SistemaMonitoramentoFrota;

/// <summary>
/// Composition Root do Sistema de Monitoramento de Frota (Arquitetura Hexagonal).
/// </summary>
public static class Program
{
    public static void Main()
    {
        Console.WriteLine("=================================================================");
        Console.WriteLine("  SISTEMA DE MONITORAMENTO DE FROTA - C# (.NET 10)");
        Console.WriteLine("  Arquitetura Hexagonal (Ports & Adapters) + GoF + GRASP");
        Console.WriteLine("=================================================================\n");

        // 1. Driven Adapters (Infraestrutura de Saída)
        IVeiculoRepository veiculoRepository = new InMemoryVeiculoRepository();
        IRoteirizadorPort roteirizador = new OsrmRoteirizadorAdapter();

        ITelemetriaDecoderPort[] decoders =
        [
            new SunTechGpsAdapter(),
            new Obd2ProtocolAdapter()
        ];

        INotificacaoPort alertaPainel = new AlertaPainelAdapter();
        INotificacaoPort auditoriaLog = new AuditoriaLogAdapter();
        INotificacaoPort manutencaoAuto = new ManutencaoAutoAdapter();

        ITelemetriaObserver[] observers =
        [
            new AlertaGestorObserver(alertaPainel),
            new AuditoriaTelemetriaObserver(auditoriaLog),
            new AgendadorManutencaoObserver(manutencaoAuto)
        ];

        // 2. Application Services (Casos de Uso)
        IGestaoFrotaUseCase gestaoFrotaService = new RoteirizacaoService(veiculoRepository, roteirizador);
        IMonitoramentoTelemetriaUseCase monitorTelemetriaService = new MonitorTelemetriaService(
            decoders,
            veiculoRepository,
            observers);

        // 3. Driving Adapters (Controladores e Receptores de Entrada)
        var frotaController = new FrotaController(gestaoFrotaService);
        var telemetriaReceiver = new TelemetriaReceiverAdapter(monitorTelemetriaService);

        // =================================================================
        // FLUXO 1: GESTÃO DE FROTA E ROTEIRIZAÇÃO
        // =================================================================
        Console.WriteLine(">>> FLUXO 1: GESTÃO DE FROTA E ROTEIRIZAÇÃO\n");

        frotaController.PostCadastrarVeiculo(TipoVeiculo.CaminhaoPesado, "ABC1D23", "Volvo FH 540", 2023, 28000);
        frotaController.PostCadastrarVeiculo(TipoVeiculo.Utilitario, "DEF4G56", "Fiat Ducato", 2022, 1500);
        frotaController.PostCadastrarVeiculo(TipoVeiculo.CarroLeve, "XYZ9K88", "VW Polo Track", 2024, 450);

        Console.WriteLine();

        var bh = new Coordenada(-19.9167, -43.9345);
        var sp = new Coordenada(-23.5505, -46.6333);
        var contagem = new Coordenada(-19.9321, -44.0539);

        frotaController.PostAtribuirRota("ABC1D23", bh, sp, 18500);
        frotaController.PostAtribuirRota("DEF4G56", bh, contagem, 900);
        // Tentativa proposital acima da capacidade do Carro Leve (450 kg)
        frotaController.PostAtribuirRota("XYZ9K88", bh, contagem, 1200);

        Console.WriteLine();
        frotaController.GetFrota();

        // =================================================================
        // FLUXO 2: MONITORAMENTO DE TELEMETRIA EM TEMPO REAL
        // =================================================================
        Console.WriteLine("\n>>> FLUXO 2: MONITORAMENTO DE TELEMETRIA EM TEMPO REAL");

        // Pacote normal via SunTech (';')
        telemetriaReceiver.ReceberPacoteBruto(
            "TCP/SunTech",
            "ST300;DEF4G56;-19.9210;-43.9800;68.0;89.5;75.0");

        // Pacote com excesso de velocidade para Caminhão Pesado (limite: 80 km/h) via SunTech (';')
        telemetriaReceiver.ReceberPacoteBruto(
            "TCP/SunTech",
            "ST300;ABC1D23;-20.4500;-44.6200;105.5;96.0;58.0");

        // Pacote crítico via OBD-II ('|=') com superaquecimento, combustível baixo e código DTC P0217
        telemetriaReceiver.ReceberPacoteBruto(
            "MQTT/OBD2",
            "OBD2|=XYZ9K88|=-19.9245|=-43.9352|=72.0|=112.4|=10.0|=P0217");

        Console.WriteLine("\n>>> ESTADO FINAL DA FROTA APÓS TELEMETRIA\n");
        frotaController.GetFrota();
    }
}
