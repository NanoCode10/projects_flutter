namespace ClinicaSePrice.Entidades;

public class EntradaHC
{
    public int IdEntrada { get; set; }
    public int IdHistoria { get; set; }
    public Profesional Profesional { get; set; } = new();
    public int? IdTurno { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Sintomas { get; set; }
    public string? Diagnostico { get; set; }
    public string? Tratamiento { get; set; }
    public string? Observaciones { get; set; }
}
