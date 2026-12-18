namespace HotelMiradorPirai.Models;

public class ListadoReservasViewModel
{
    public IReadOnlyList<Reserva> Reservas { get; init; } = [];

    public string? TipoSeleccionado { get; init; }

    public IReadOnlyList<HabitacionInfo> TiposHabitacion { get; init; } = HabitacionCatalogo.Todas;

    public int CantidadTotal { get; init; }

    public decimal TotalGeneral { get; init; }

    public decimal TotalMostrado { get; init; }

    public string? TipoSeleccionadoNombre => HabitacionCatalogo.Obtener(TipoSeleccionado)?.Nombre;

    public string TotalGeneralTexto => Formato.Moneda(TotalGeneral);

    public string TotalMostradoTexto => Formato.Moneda(TotalMostrado);

    public bool HayFiltro => TipoSeleccionado is not null;
}
