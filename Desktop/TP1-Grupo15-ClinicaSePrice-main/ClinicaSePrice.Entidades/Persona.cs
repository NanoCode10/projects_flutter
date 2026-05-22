namespace ClinicaSePrice.Entidades;

public class Persona
{
    public int IdPersona { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public DateTime? FechaNacimiento { get; set; }

    public string NombreCompleto => $"{Apellido}, {Nombre}";
}
