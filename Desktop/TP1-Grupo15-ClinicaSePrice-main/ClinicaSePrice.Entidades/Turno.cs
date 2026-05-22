namespace ClinicaSePrice.Entidades;

public class Turno
{
    public int IdTurno { get; set; }
    public TipoTurno Tipo { get; set; }
    public Paciente Paciente { get; set; } = new();
    public Profesional? Profesional { get; set; }
    public TipoEstudio? TipoEstudio { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Consultorio { get; set; }
    public string? Sector { get; set; }
    public EstadoTurno Estado { get; set; } = EstadoTurno.PENDIENTE;
    public ModalidadPago? ModalidadPago { get; set; }
    public DateTime FechaCreacion { get; set; }

    public string Descripcion => Tipo switch
    {
        TipoTurno.CONSULTORIO => $"{Profesional?.Especialidad.Nombre} - {Profesional?.NombreCompleto}",
        TipoTurno.ESTUDIO     => $"{TipoEstudio?.Nombre} ({TipoEstudio?.Sector})",
        _ => string.Empty
    };
}
