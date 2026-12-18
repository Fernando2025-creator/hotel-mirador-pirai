namespace HotelMiradorPirai.Models;

public static class DocumentosCatalogo
{
    public const string Cedula = "Cedula";
    public const string Pasaporte = "Pasaporte";

    public static bool EsValido(string? codigo) =>
        codigo is Cedula or Pasaporte;

    public static string Nombre(string? codigo) => codigo switch
    {
        Cedula => "Cédula",
        Pasaporte => "Pasaporte",
        _ => "—"
    };
}
