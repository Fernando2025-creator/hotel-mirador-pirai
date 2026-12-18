using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HotelMiradorPirai.Models;

/// <summary>
/// Reglas de servidor que relacionan varios campos o que dependen del catálogo.
/// Se ejecutan siempre después de las validaciones básicas de DataAnnotations.
/// </summary>
public static class ReservaValidador
{
    public static void ValidarReglasCruzadas(Reserva reserva, ModelStateDictionary modelState)
    {
        // Huésped: mínimo 3 caracteres (el máximo y el obligatorio los controla DataAnnotations).
        if (!TieneError(modelState, nameof(Reserva.Huesped)))
        {
            var huesped = reserva.Huesped ?? string.Empty;
            if (huesped.Length is > 0 and < 3)
            {
                modelState.AddModelError(nameof(Reserva.Huesped), "El nombre del huésped debe tener al menos 3 caracteres.");
            }
        }

        // Tipo de documento: solo los valores del catálogo.
        if (!TieneError(modelState, nameof(Reserva.TipoDocumento))
            && !string.IsNullOrEmpty(reserva.TipoDocumento)
            && !DocumentosCatalogo.EsValido(reserva.TipoDocumento))
        {
            modelState.AddModelError(nameof(Reserva.TipoDocumento), "Selecciona si el documento es Cédula o Pasaporte.");
        }

        // Tipo de habitación: solo los valores del catálogo oficial.
        if (!TieneError(modelState, nameof(Reserva.TipoHabitacion))
            && !string.IsNullOrEmpty(reserva.TipoHabitacion)
            && HabitacionCatalogo.Obtener(reserva.TipoHabitacion) is null)
        {
            modelState.AddModelError(nameof(Reserva.TipoHabitacion), "Selecciona un tipo de habitación válido.");
        }

        // Capacidad de la habitación elegida.
        var habitacion = HabitacionCatalogo.Obtener(reserva.TipoHabitacion);
        if (habitacion is not null
            && reserva.CantidadPersonas is >= 1 and <= 5
            && !TieneError(modelState, nameof(Reserva.CantidadPersonas))
            && reserva.CantidadPersonas.Value > habitacion.Capacidad)
        {
            var capacidadTexto = habitacion.Capacidad == 1 ? "1 persona" : $"{habitacion.Capacidad} personas";
            modelState.AddModelError(
                nameof(Reserva.CantidadPersonas),
                $"La cantidad de personas no puede superar la capacidad de la habitación {habitacion.Nombre} (máximo {capacidadTexto}).");
        }

        // Fecha de entrada: hoy en adelante.
        if (!TieneError(modelState, nameof(Reserva.FechaEntrada))
            && reserva.FechaEntrada.HasValue
            && reserva.FechaEntrada.Value.Date < DateTime.Today)
        {
            modelState.AddModelError(nameof(Reserva.FechaEntrada), "La fecha de entrada debe ser hoy o una fecha posterior.");
        }

        // Fecha de salida: posterior a la entrada y máximo 30 noches.
        if (reserva.FechaEntrada.HasValue && reserva.FechaSalida.HasValue)
        {
            var entrada = reserva.FechaEntrada.Value.Date;
            var salida = reserva.FechaSalida.Value.Date;

            if (salida <= entrada)
            {
                AgregarErrorSiNoExiste(modelState, nameof(Reserva.FechaSalida),
                    "La fecha de salida debe ser posterior a la fecha de entrada.");
            }
            else if ((salida - entrada).Days > 30)
            {
                AgregarErrorSiNoExiste(modelState, nameof(Reserva.FechaSalida),
                    "La estadía no puede superar las 30 noches.");
            }
        }
    }

    private static void AgregarErrorSiNoExiste(ModelStateDictionary modelState, string campo, string mensaje)
    {
        if (!TieneError(modelState, campo))
        {
            modelState.AddModelError(campo, mensaje);
        }
    }

    private static bool TieneError(ModelStateDictionary modelState, string campo)
    {
        return modelState.TryGetValue(campo, out var entrada) && entrada.Errors.Count > 0;
    }
}
