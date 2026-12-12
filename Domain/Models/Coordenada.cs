namespace SistemaMonitoramentoFrota.Domain.Models;

/// <summary>
/// Representa uma coordenada geográfica (latitude e longitude em graus decimais).
/// </summary>
public readonly record struct Coordenada
{
    public double Latitude { get; }
    public double Longitude { get; }

    public Coordenada(double latitude, double longitude)
    {
        if (latitude is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude deve estar entre -90 e 90 graus.");

        if (longitude is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude deve estar entre -180 e 180 graus.");

        Latitude = latitude;
        Longitude = longitude;
    }

    /// <summary>
    /// Calcula a distância aproximada em quilômetros até outra coordenada usando a fórmula de Haversine.
    /// </summary>
    public double CalcularDistanciaKm(Coordenada destino)
    {
        const double raioTerraKm = 6371.0;

        double dLat = GrausParaRadianos(destino.Latitude - Latitude);
        double dLon = GrausParaRadianos(destino.Longitude - Longitude);

        double lat1Rad = GrausParaRadianos(Latitude);
        double lat2Rad = GrausParaRadianos(destino.Latitude);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(raioTerraKm * c, 2);
    }

    private static double GrausParaRadianos(double graus) => graus * (Math.PI / 180.0);

    public override string ToString() => $"({Latitude:F4}, {Longitude:F4})";
}
