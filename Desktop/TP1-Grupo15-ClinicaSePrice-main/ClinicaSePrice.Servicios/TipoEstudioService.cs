using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class TipoEstudioService
{
    private readonly TipoEstudioDAO _dao = new();

    public List<TipoEstudio> ListarTodos() => _dao.ListarTodos();

    public List<TipoEstudio> Buscar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? _dao.ListarTodos() : _dao.BuscarPorTexto(texto.Trim());

    public List<string> ListarSectores() => _dao.ListarSectores();

    public int Registrar(TipoEstudio t)
    {
        Validar(t);
        if (_dao.BuscarPorNombre(t.Nombre) is not null)
            throw new InvalidOperationException($"Ya existe un tipo de estudio llamado '{t.Nombre}'.");
        return _dao.Registrar(t);
    }

    public void Actualizar(TipoEstudio t)
    {
        Validar(t);
        if (t.IdTipoEstudio <= 0)
            throw new ArgumentException("Identificación inválida.");
        var porNombre = _dao.BuscarPorNombre(t.Nombre);
        if (porNombre is not null && porNombre.IdTipoEstudio != t.IdTipoEstudio)
            throw new InvalidOperationException($"Ya existe otro tipo de estudio llamado '{t.Nombre}'.");
        _dao.Actualizar(t);
    }

    public void Eliminar(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Id inválido.");
        _dao.Eliminar(id);
    }

    private static void Validar(TipoEstudio t)
    {
        if (string.IsNullOrWhiteSpace(t.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(t.Sector))
            throw new ArgumentException("El sector es obligatorio.");
        if (t.DuracionMin <= 0)
            throw new ArgumentException("La duración debe ser mayor a 0 minutos.");
    }
}
