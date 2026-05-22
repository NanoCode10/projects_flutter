using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class LlamadorService
{
    private readonly ColaEsperaDAO _dao = new();

    public List<string> ListarSectores() => _dao.ListarSectoresActivos();

    public List<ColaEspera> ListarCola(string sector)
    {
        if (string.IsNullOrWhiteSpace(sector))
            throw new ArgumentException("Debe indicar un sector.");
        return _dao.ListarPorSector(sector);
    }

    // Llama al siguiente paciente EN_ESPERA del sector (menor número de orden).
    // Devuelve la entrada llamada o null si no hay nadie esperando.
    public ColaEspera? LlamarSiguiente(string sector)
    {
        if (string.IsNullOrWhiteSpace(sector))
            throw new ArgumentException("Debe indicar un sector.");

        var proximo = _dao.ProximoEnEspera(sector);
        if (proximo is null) return null;

        _dao.CambiarEstado(proximo.IdCola, EstadoCola.LLAMADO);
        proximo.Estado = EstadoCola.LLAMADO;
        return proximo;
    }

    public void MarcarEnAtencion(int idCola)
    {
        var c = _dao.BuscarPorId(idCola)
            ?? throw new InvalidOperationException("La entrada de cola no existe.");
        if (c.Estado is not (EstadoCola.LLAMADO or EstadoCola.EN_ESPERA))
            throw new InvalidOperationException(
                $"No se puede poner en atención: la entrada está {c.Estado}.");
        _dao.CambiarEstado(idCola, EstadoCola.EN_ATENCION);
    }

    public void MarcarAusente(int idCola)
    {
        var c = _dao.BuscarPorId(idCola)
            ?? throw new InvalidOperationException("La entrada de cola no existe.");
        if (c.Estado == EstadoCola.FINALIZADO)
            throw new InvalidOperationException("La atención ya fue finalizada.");
        _dao.MarcarAusente(idCola);
    }

    public ColaEspera? BuscarPorId(int idCola) => _dao.BuscarPorId(idCola);
}
