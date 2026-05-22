namespace ClinicaSePrice.Entidades;

public class Paciente : Persona
{
    public int IdPaciente { get; set; }
    public ObraSocial? ObraSocial { get; set; }
    public string? NumeroAfiliado { get; set; }

    public bool TieneCobertura => ObraSocial is { Activo: true };
}
