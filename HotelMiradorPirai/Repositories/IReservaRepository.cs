using HotelMiradorPirai.Models;

namespace HotelMiradorPirai.Repositories;

public interface IReservaRepository
{
    IReadOnlyList<Reserva> ObtenerTodas();

    Reserva Agregar(Reserva reserva);
}
