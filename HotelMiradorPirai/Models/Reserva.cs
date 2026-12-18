using System.ComponentModel.DataAnnotations;

namespace HotelMiradorPirai.Models;

/// <summary>
/// Datos de una reserva. Las propiedades de texto recortan los espacios extremos al asignarse,
/// de modo que las validaciones midan realmente lo que escribió la persona.
/// </summary>
public class Reserva
{
    private string? _huesped;
    private string? _numeroDocumento;
    private string? _correo;

    public int Id { get; set; }

    [Display(Name = "Huésped")]
    [Required(ErrorMessage = "Ingresa el nombre del huésped.")]
    [StringLength(60, ErrorMessage = "El nombre del huésped no puede superar los 60 caracteres.")]
    public string? Huesped
    {
        get => _huesped;
        set => _huesped = value?.Trim();
    }

    [Display(Name = "Tipo de documento")]
    [Required(ErrorMessage = "Selecciona si el documento es Cédula o Pasaporte.")]
    public string? TipoDocumento { get; set; }

    [Display(Name = "Número de documento")]
    [Required(ErrorMessage = "Ingresa el número de documento.")]
    [StringLength(30, ErrorMessage = "El número de documento no puede superar los 30 caracteres.")]
    public string? NumeroDocumento
    {
        get => _numeroDocumento;
        set => _numeroDocumento = value?.Trim();
    }

    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "Ingresa el correo electrónico.")]
    [DataType(DataType.EmailAddress)]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Ingresa un correo válido, por ejemplo nombre@correo.com.")]
    [StringLength(120, ErrorMessage = "El correo electrónico no puede superar los 120 caracteres.")]
    public string? Correo
    {
        get => _correo;
        set => _correo = value?.Trim();
    }

    [Display(Name = "Tipo de habitación")]
    [Required(ErrorMessage = "Selecciona el tipo de habitación.")]
    public string? TipoHabitacion { get; set; }

    [Display(Name = "Cantidad de personas")]
    [Required(ErrorMessage = "Ingresa la cantidad de personas.")]
    [Range(1, 5, ErrorMessage = "La cantidad de personas debe estar entre 1 y 5.")]
    public int? CantidadPersonas { get; set; }

    [Display(Name = "Fecha de entrada")]
    [Required(ErrorMessage = "Selecciona la fecha de entrada.")]
    [DataType(DataType.Date)]
    public DateTime? FechaEntrada { get; set; }

    [Display(Name = "Fecha de salida")]
    [Required(ErrorMessage = "Selecciona la fecha de salida.")]
    [DataType(DataType.Date)]
    public DateTime? FechaSalida { get; set; }

    // Propiedades calculadas: no se enlazan desde el formulario.
    public int Noches =>
        FechaEntrada.HasValue && FechaSalida.HasValue && FechaSalida.Value.Date > FechaEntrada.Value.Date
            ? (FechaSalida.Value.Date - FechaEntrada.Value.Date).Days
            : 0;

    public decimal PrecioPorNoche => HabitacionCatalogo.Obtener(TipoHabitacion)?.PrecioPorNoche ?? 0m;

    public decimal Total => Noches * PrecioPorNoche;

    public bool EntraHoy => FechaEntrada.HasValue && FechaEntrada.Value.Date == DateTime.Today;

    public string HabitacionNombre => HabitacionCatalogo.Obtener(TipoHabitacion)?.Nombre ?? "—";

    public string DocumentoNombre => DocumentosCatalogo.Nombre(TipoDocumento);

    public string FechaEntradaTexto => Formato.Fecha(FechaEntrada);

    public string FechaSalidaTexto => Formato.Fecha(FechaSalida);

    public string TotalTexto => Formato.Moneda(Total);

    public string Iniciales
    {
        get
        {
            var partes = (Huesped ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (partes.Length == 0)
            {
                return "?";
            }

            var iniciales = string.Concat(partes.Take(2).Select(p => char.ToUpperInvariant(p[0])));
            return iniciales.Length > 0 ? iniciales : "?";
        }
    }
}
