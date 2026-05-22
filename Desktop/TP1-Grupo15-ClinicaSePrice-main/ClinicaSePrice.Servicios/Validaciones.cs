using System.Text.RegularExpressions;

namespace ClinicaSePrice.Servicios;

// Validaciones de formato de entradas en el límite del sistema (input de
// usuario). Lanzan ArgumentException con un mensaje claro para que la UI
// lo muestre tal cual.
public static partial class Validaciones
{
    [GeneratedRegex(@"^\d{7,9}$")]
    private static partial Regex RxDni();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex RxEmail();

    [GeneratedRegex(@"^[\d\s\-\(\)\+]{6,25}$")]
    private static partial Regex RxTelefono();

    public static void ValidarDni(string? dni)
    {
        if (string.IsNullOrWhiteSpace(dni) || !RxDni().IsMatch(dni.Trim()))
            throw new ArgumentException("El DNI debe ser numérico, de 7 a 9 dígitos.");
    }

    // Email y teléfono son opcionales: solo se validan si vienen cargados.
    public static void ValidarEmailOpcional(string? email)
    {
        if (!string.IsNullOrWhiteSpace(email) && !RxEmail().IsMatch(email.Trim()))
            throw new ArgumentException("El email no tiene un formato válido.");
    }

    public static void ValidarTelefonoOpcional(string? telefono)
    {
        if (!string.IsNullOrWhiteSpace(telefono) && !RxTelefono().IsMatch(telefono.Trim()))
            throw new ArgumentException(
                "El teléfono solo puede contener dígitos, espacios y los signos - ( ) +.");
    }
}
