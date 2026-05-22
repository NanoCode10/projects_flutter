namespace ClinicaSePrice.DAL;

public class ConexionDbConfig
{
    public string Servidor { get; set; } = string.Empty;
    public string BaseDatos { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Puerto { get; set; }
}
