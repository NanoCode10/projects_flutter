namespace ClinicaSePrice.Entidades;

public class Insumo
{
    public int IdInsumo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }

    public bool BajoStock => StockActual <= StockMinimo;
}
