namespace ClinicaSePrice.Entidades;

public class Usuario
{
    public int IdUsuario { get; set; }
    public Persona Persona { get; set; } = new();
    public Rol Rol { get; set; } = new();
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
