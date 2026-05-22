using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class EstudioService
{
    private readonly EstudioRealizadoDAO _estudioDao = new();
    private readonly TurnoDAO            _turnoDao   = new();
    private readonly OrdenServicioDAO    _ordenDao   = new();
    private readonly TipoEstudioDAO      _tipoDao    = new();

    // Resuelve el tipo de estudio según de dónde viene la entrada de cola:
    // turno de estudio, orden de servicio, o null (walk-in: el operador
    // debe elegirlo manualmente).
    public TipoEstudio? ResolverTipoEstudio(ColaEspera cola)
    {
        if (cola.IdTurno is int idTurno)
            return _turnoDao.BuscarPorId(idTurno)?.TipoEstudio;

        if (cola.IdOrden is int idOrden)
        {
            var idTe = _ordenDao.ObtenerIdTipoEstudio(idOrden);
            return idTe is int id ? _tipoDao.BuscarPorId(id) : null;
        }

        return null;
    }

    // CU-B-003: registra el estudio, descuenta insumos y cierra el circuito.
    // Devuelve el código de comprobante generado.
    public string RegistrarEstudio(ColaEspera cola, TipoEstudio tipo, Profesional profesional,
        string? observaciones, IReadOnlyDictionary<int, int> insumosUsados)
    {
        if (cola is null || cola.IdCola <= 0)
            throw new ArgumentException("Entrada de cola inválida.");
        if (cola.Paciente.IdPaciente <= 0)
            throw new ArgumentException("Paciente inválido.");
        if (tipo is null || tipo.IdTipoEstudio <= 0)
            throw new ArgumentException("Debe indicarse el tipo de estudio realizado.");
        if (profesional is null || profesional.IdProfesional <= 0)
            throw new InvalidOperationException(
                "Tu usuario no tiene una ficha de profesional asociada; no podés registrar estudios.");
        if (cola.Estado == EstadoCola.FINALIZADO)
            throw new InvalidOperationException("Esta atención ya fue finalizada.");

        var comprobante = $"EST-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];

        var estudio = new EstudioRealizado
        {
            Paciente      = cola.Paciente,
            TipoEstudio   = tipo,
            Profesional   = profesional,
            IdTurno       = cola.IdTurno,
            IdOrden       = cola.IdOrden,
            Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
            ComprobanteCodigo = comprobante
        };

        var usados = insumosUsados
            .Where(kv => kv.Value > 0)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

        _estudioDao.RegistrarYCerrar(estudio, usados, cola.IdCola, cola.IdTurno, cola.IdOrden);
        return comprobante;
    }
}
