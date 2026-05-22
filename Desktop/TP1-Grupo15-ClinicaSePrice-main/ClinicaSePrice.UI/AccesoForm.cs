using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

// Defensa en profundidad: además de deshabilitar el botón en el menú,
// cada Form sensible verifica el rol al abrirse. SUPERADMIN pasa siempre.
public static class AccesoForm
{
    public static bool Verificar(Form form, params string[] rolesPermitidos)
    {
        var rol = SesionActual.RolActual;
        if (rol == Roles.Superadmin || rolesPermitidos.Contains(rol))
            return true;

        MessageBox.Show(
            "No tenés permisos para acceder a esta funcionalidad.",
            "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        form.BeginInvoke(form.Close);
        return false;
    }
}
