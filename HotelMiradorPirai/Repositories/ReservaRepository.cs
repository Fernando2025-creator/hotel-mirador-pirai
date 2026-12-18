using HotelMiradorPirai.Models;

namespace HotelMiradorPirai.Repositories;

/// <summary>
/// Almacenamiento en memoria compartido por toda la aplicación.
/// La consigna lo permite: los datos se pierden al reiniciar el servidor.
/// </summary>
public sealed class ReservaRepository : IReservaRepository
{
    private readonly List<Reserva> _reservas = [];
    private readonly object _bloqueo = new();
    private int _siguienteId = 1;

    public IReadOnlyList<Reserva> ObtenerTodas()
    {
        lock (_bloqueo)
        {
            // La reserva más reciente aparece primero para que se vea al volver del formulario.
            return _reservas.OrderByDescending(r => r.Id).ToList();
        }
    }

    public Reserva Agregar(Reserva reserva)
    {
        lock (_bloqueo)
        {
            reserva.Id = _siguienteId++;
            _reservas.Add(reserva);
            return reserva;
        }
    }
}
