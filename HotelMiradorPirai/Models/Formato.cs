using System.Globalization;

namespace HotelMiradorPirai.Models;

/// <summary>
/// Formatos de presentación usados en las vistas (fechas dd/MM/yyyy y montos en bolivianos).
/// </summary>
public static class Formato
{
    private static readonly NumberFormatInfo NumeroBoliviano = new()
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ","
    };

    public static string Moneda(decimal monto) => $"Bs {monto.ToString("N0", NumeroBoliviano)}";

    public static string Fecha(DateTime? fecha) =>
        fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : "—";
}
