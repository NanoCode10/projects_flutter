using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class ObraSocialService
{
    private readonly ObraSocialDAO _dao = new();

    public List<ObraSocial> ListarActivas() => _dao.ListarActivas();

    public List<ObraSocial> ListarTodas() => _dao.ListarTodas();

    public List<ObraSocial> Buscar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? _dao.ListarTodas() : _dao.BuscarPorTexto(texto.Trim());

    public int Registrar(ObraSocial os)
    {
        Validar(os);
        if (_dao.BuscarPorNombre(os.Nombre) is not null)
            throw new InvalidOperationException($"Ya existe una obra social llamada '{os.Nombre}'.");
        return _dao.Registrar(os);
    }

    public void Actualizar(ObraSocial os)
    {
        Validar(os);
        if (os.IdObraSocial <= 0)
            throw new ArgumentException("Identificación inválida.");
        var porNombre = _dao.BuscarPorNombre(os.Nombre);
        if (porNombre is not null && porNombre.IdObraSocial != os.IdObraSocial)
            throw new InvalidOperationException($"Ya existe otra obra social llamada '{os.Nombre}'.");
        _dao.Actualizar(os);
    }

    public void CambiarEstado(int idObraSocial, bool activo)
    {
        if (idObraSocial <= 0)
            throw new ArgumentException("Id inválido.");
        _dao.CambiarEstado(idObraSocial, activo);
    }

    private static void Validar(ObraSocial os)
    {
        if (string.IsNullOrWhiteSpace(os.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
    }
}
