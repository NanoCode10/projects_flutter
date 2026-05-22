using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class InsumoService
{
    private readonly InsumoDAO _dao = new();

    public List<Insumo> ListarTodos() => _dao.ListarTodos();

    public List<Insumo> Buscar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? _dao.ListarTodos() : _dao.BuscarPorTexto(texto.Trim());

    public int Registrar(Insumo i)
    {
        Validar(i);
        if (_dao.BuscarPorNombre(i.Nombre) is not null)
            throw new InvalidOperationException($"Ya existe un insumo llamado '{i.Nombre}'.");
        return _dao.Registrar(i);
    }

    public void Actualizar(Insumo i)
    {
        Validar(i);
        if (i.IdInsumo <= 0)
            throw new ArgumentException("Identificación inválida.");
        var porNombre = _dao.BuscarPorNombre(i.Nombre);
        if (porNombre is not null && porNombre.IdInsumo != i.IdInsumo)
            throw new InvalidOperationException($"Ya existe otro insumo llamado '{i.Nombre}'.");
        _dao.Actualizar(i);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Id inválido.");
        _dao.Eliminar(id);
    }

    private static void Validar(Insumo i)
    {
        if (string.IsNullOrWhiteSpace(i.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (i.StockActual < 0 || i.StockMinimo < 0)
            throw new ArgumentException("Los stocks no pueden ser negativos.");
    }
}
