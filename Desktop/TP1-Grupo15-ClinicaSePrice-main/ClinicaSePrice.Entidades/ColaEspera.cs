namespace ClinicaSePrice.Entidades;

public class ColaEspera
{
    public int IdCola { get; set; }
    public Paciente Paciente { get; set; } = new();
    public int? IdTurno { get; set; }
    public int? IdOrden { get; set; }
    public string Sector { get; set; } = string.Empty;
    public int NumeroOrden { get; set; }
    public EstadoCola Estado { get; set; } = EstadoCola.EN_ESPERA;
    public DateTime FechaIngreso { get; set; }
}
