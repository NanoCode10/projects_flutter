namespace ClinicaSePrice.Entidades;

public class TipoEstudio
{
    public int IdTipoEstudio { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public bool RequiereAyuno { get; set; }
    public string? PreparacionPrevia { get; set; }
    public int DuracionMin { get; set; } = 30;
}
