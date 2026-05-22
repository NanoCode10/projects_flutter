namespace ClinicaSePrice.Entidades;

// DTO de presentación: un hueco libre en la agenda de un profesional.
// No se persiste; se calcula expandiendo la agenda y descontando turnos tomados.
public class SlotDisponible
{
    public int IdProfesional { get; set; }
    public DateTime FechaHora { get; set; }
    public int DuracionMin { get; set; }
    public string? Consultorio { get; set; }

    public string Fecha => FechaHora.ToString("dd/MM/yyyy");
    public string Hora  => FechaHora.ToString("HH:mm");
    public string DiaNombre => FechaHora.ToString("dddd", new System.Globalization.CultureInfo("es-AR"));
}
