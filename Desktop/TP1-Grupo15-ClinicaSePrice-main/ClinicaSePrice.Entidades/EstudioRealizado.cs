namespace ClinicaSePrice.Entidades;

public class EstudioRealizado
{
    public int IdEstudioRealizado { get; set; }
    public Paciente Paciente { get; set; } = new();
    public TipoEstudio TipoEstudio { get; set; } = new();
    public int? IdTurno { get; set; }
    public int? IdOrden { get; set; }
    public Profesional Profesional { get; set; } = new();
    public DateTime FechaHora { get; set; }
    public string? Observaciones { get; set; }
    public string ComprobanteCodigo { get; set; } = string.Empty;
}
