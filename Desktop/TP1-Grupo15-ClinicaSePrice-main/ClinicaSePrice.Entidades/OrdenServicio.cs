namespace ClinicaSePrice.Entidades;

public class OrdenServicio
{
    public int IdOrden { get; set; }
    public Paciente Paciente { get; set; } = new();
    public TipoEstudio TipoEstudio { get; set; } = new();
    public Profesional ProfesionalSolicitante { get; set; } = new();
    public SectorOrigen SectorOrigen { get; set; }
    public string? Ubicacion { get; set; }
    public string? Preparacion { get; set; }
    public EstadoOrdenServicio Estado { get; set; } = EstadoOrdenServicio.PENDIENTE;
    public DateTime FechaCreacion { get; set; }
}
