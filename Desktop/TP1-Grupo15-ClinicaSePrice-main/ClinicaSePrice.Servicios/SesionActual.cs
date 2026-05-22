using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public static class SesionActual
{
    public static Usuario? Usuario { get; set; }

    public static string RolActual => Usuario?.Rol.Nombre ?? string.Empty;

    public static bool TieneRol(string nombreRol) =>
        string.Equals(RolActual, nombreRol, StringComparison.OrdinalIgnoreCase);

    public static void CerrarSesion() => Usuario = null;
}
