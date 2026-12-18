using System.Diagnostics;
using HotelMiradorPirai.Models;
using HotelMiradorPirai.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HotelMiradorPirai.Controllers;

public class ReservasController : Controller
{
    private readonly IReservaRepository _repositorio;

    public ReservasController(IReservaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // GET: / o /Reservas?tipoHabitacion=Doble
    [HttpGet]
    public IActionResult Index(string? tipoHabitacion)
    {
        var todas = _repositorio.ObtenerTodas();
        var tipoSeleccionado = HabitacionCatalogo.Obtener(tipoHabitacion)?.Codigo;

        IReadOnlyList<Reserva> mostradas = tipoSeleccionado is null
            ? todas
            : todas.Where(r => r.TipoHabitacion == tipoSeleccionado).ToList();

        var modelo = new ListadoReservasViewModel
        {
            Reservas = mostradas,
            TipoSeleccionado = tipoSeleccionado,
            TiposHabitacion = HabitacionCatalogo.Todas,
            CantidadTotal = todas.Count,
            TotalGeneral = todas.Sum(r => r.Total),
            TotalMostrado = mostradas.Sum(r => r.Total)
        };

        return View(modelo);
    }

    // GET: /Reservas/Crear
    [HttpGet]
    public IActionResult Crear()
    {
        // El formulario inicia vacío; las fechas se validan y se ayudan con el calendario.
        return View(new Reserva());
    }

    // POST: /Reservas/Crear
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Reserva reserva)
    {
        // Las reglas cruzadas se ejecutan siempre, aunque el navegador no haya validado nada.
        ReservaValidador.ValidarReglasCruzadas(reserva, ModelState);

        if (!ModelState.IsValid)
        {
            // Se devuelve el mismo modelo para conservar todo lo que la persona escribió.
            return View(reserva);
        }

        _repositorio.Agregar(reserva);
        TempData["Mensaje"] = $"Reserva de {reserva.Huesped} registrada correctamente.";

        // Patrón PRG: después de guardar se redirige para evitar envíos duplicados al recargar.
        return RedirectToAction(nameof(Index));
    }

    // GET: /Reservas/Error
    [HttpGet]
    public IActionResult Error()
    {
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
