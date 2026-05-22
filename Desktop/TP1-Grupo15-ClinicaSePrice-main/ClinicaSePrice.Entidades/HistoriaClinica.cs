namespace ClinicaSePrice.Entidades;

public class HistoriaClinica
{
    public int IdHistoria { get; set; }
    public Paciente Paciente { get; set; } = new();
    public DateTime FechaApertura { get; set; }
    public List<EntradaHC> Entradas { get; set; } = new();
}
