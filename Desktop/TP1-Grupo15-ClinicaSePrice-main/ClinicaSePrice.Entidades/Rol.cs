namespace ClinicaSePrice.Entidades;

public class Rol
{
    public int IdRol { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public static class Roles
{
    public const string Administrativo = "ADMINISTRATIVO";
    public const string Recepcionista  = "RECEPCIONISTA";
    public const string Medico         = "MEDICO";
    public const string Tecnico        = "TECNICO";
    public const string Paciente       = "PACIENTE";
    public const string Superadmin     = "SUPERADMIN";
}
