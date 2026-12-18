namespace HotelMiradorPirai.Models;

/// <summary>
/// Habitación disponible en el hotel. El precio y la capacidad son la fuente oficial
/// para calcular y validar una reserva; nunca se toman de los datos enviados por el cliente.
/// </summary>
public sealed record HabitacionInfo(string Codigo, string Nombre, int Capacidad, decimal PrecioPorNoche)
{
    public string CapacidadTexto => Capacidad == 1 ? "1 persona" : $"{Capacidad} personas";

    public string OpcionTexto => $"{Nombre} ({CapacidadTexto}, {Formato.Moneda(PrecioPorNoche)})";

    public string DescripcionTexto => $"Capacidad máxima: {CapacidadTexto} · Precio por noche: {Formato.Moneda(PrecioPorNoche)}";
}

public static class HabitacionCatalogo
{
    public static readonly IReadOnlyList<HabitacionInfo> Todas =
    [
        new HabitacionInfo("Simple", "Simple", 1, 180m),
        new HabitacionInfo("Doble", "Doble", 2, 260m),
        new HabitacionInfo("Familiar", "Familiar", 5, 420m)
    ];

    public static HabitacionInfo? Obtener(string? codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return null;
        }

        return Todas.FirstOrDefault(h => string.Equals(h.Codigo, codigo, StringComparison.Ordinal));
    }
}
