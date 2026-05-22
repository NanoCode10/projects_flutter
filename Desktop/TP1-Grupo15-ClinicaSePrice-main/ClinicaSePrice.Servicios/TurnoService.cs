using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class TurnoService
{
    private readonly TurnoDAO     _turnoDao    = new();
    private readonly AgendaDAO    _agendaDao   = new();
    private readonly PacienteDAO  _pacienteDao = new();

    // Expande la agenda semanal del profesional en slots concretos dentro
    // del rango [desde, hasta], descontando los turnos ya tomados y los
    // horarios que ya pasaron.
    public List<SlotDisponible> GenerarSlotsDisponibles(int idProfesional, DateTime desde, DateTime hasta)
    {
        if (idProfesional <= 0)
            throw new ArgumentException("Debe seleccionar un profesional.");
        if (hasta < desde)
            throw new ArgumentException("La fecha 'hasta' no puede ser anterior a 'desde'.");
        if ((hasta - desde).TotalDays > 60)
            throw new ArgumentException("El rango no puede superar los 60 días.");

        var agenda = _agendaDao.ListarPorProfesional(idProfesional);
        if (agenda.Count == 0)
            return new List<SlotDisponible>();

        var diaDesde = desde.Date;
        var diaHasta = hasta.Date;
        var ocupados = _turnoDao.ListarHorariosOcupados(
            idProfesional, diaDesde, diaHasta.AddDays(1));

        var ahora = DateTime.Now;
        var slots = new List<SlotDisponible>();

        for (var dia = diaDesde; dia <= diaHasta; dia = dia.AddDays(1))
        {
            var diaSemana = ANuestroDia(dia.DayOfWeek);
            foreach (var bloque in agenda.Where(b => b.DiaSemana == diaSemana))
            {
                for (var hora = bloque.HoraInicio;
                     hora + TimeSpan.FromMinutes(bloque.DuracionTurnoMin) <= bloque.HoraFin;
                     hora += TimeSpan.FromMinutes(bloque.DuracionTurnoMin))
                {
                    var fechaHora = dia.Add(hora);
                    if (fechaHora <= ahora) continue;
                    if (ocupados.Contains(fechaHora)) continue;

                    slots.Add(new SlotDisponible
                    {
                        IdProfesional = idProfesional,
                        FechaHora     = fechaHora,
                        DuracionMin   = bloque.DuracionTurnoMin,
                        Consultorio   = bloque.Consultorio
                    });
                }
            }
        }

        return slots.OrderBy(s => s.FechaHora).ToList();
    }

    public int TomarTurnoConsultorio(Paciente paciente, Profesional profesional,
        DateTime fechaHora, string? consultorio)
    {
        if (paciente is null || paciente.IdPaciente <= 0)
            throw new ArgumentException("Debe seleccionar un paciente válido.");
        if (profesional is null || profesional.IdProfesional <= 0)
            throw new ArgumentException("Debe seleccionar un profesional válido.");
        if (fechaHora <= DateTime.Now)
            throw new ArgumentException("No se puede tomar un turno en el pasado.");

        // Re-validar contra concurrencia: otro pudo haber tomado el slot.
        if (_turnoDao.ProfesionalTieneTurnoEn(profesional.IdProfesional, fechaHora))
            throw new InvalidOperationException(
                "Ese horario ya fue ocupado por otro turno. Actualizá la disponibilidad.");

        if (_turnoDao.PacienteTieneTurnoEn(paciente.IdPaciente, fechaHora))
            throw new InvalidOperationException(
                "El paciente ya tiene otro turno asignado en ese mismo horario.");

        var turno = new Turno
        {
            Tipo        = TipoTurno.CONSULTORIO,
            Paciente    = paciente,
            Profesional = profesional,
            FechaHora   = fechaHora,
            Consultorio = consultorio,
            Estado      = EstadoTurno.PENDIENTE
        };

        return _turnoDao.Registrar(turno);
    }

    // Horario de atención de los sectores de estudios (no hay tabla de agenda
    // para estudios como sí la hay para consultorios): Lun-Vie 08:00 a 16:00.
    private static readonly TimeSpan EstudioApertura = new(8, 0, 0);
    private static readonly TimeSpan EstudioCierre   = new(16, 0, 0);

    // CU-B-001: genera los slots disponibles para un tipo de estudio en el
    // rango, usando el horario fijo del sector y la duración del estudio,
    // descontando turnos de estudio ya tomados y horarios pasados.
    public List<SlotDisponible> GenerarSlotsEstudio(TipoEstudio tipo, DateTime desde, DateTime hasta)
    {
        if (tipo is null || tipo.IdTipoEstudio <= 0)
            throw new ArgumentException("Debe seleccionar un tipo de estudio.");
        if (hasta < desde)
            throw new ArgumentException("La fecha 'hasta' no puede ser anterior a 'desde'.");
        if ((hasta - desde).TotalDays > 60)
            throw new ArgumentException("El rango no puede superar los 60 días.");
        if (tipo.DuracionMin <= 0)
            throw new InvalidOperationException("El tipo de estudio no tiene una duración válida.");

        var diaDesde = desde.Date;
        var diaHasta = hasta.Date;
        var ocupados = _turnoDao.ListarHorariosOcupadosEstudio(
            tipo.IdTipoEstudio, diaDesde, diaHasta.AddDays(1));

        var ahora = DateTime.Now;
        var paso  = TimeSpan.FromMinutes(tipo.DuracionMin);
        var slots = new List<SlotDisponible>();

        for (var dia = diaDesde; dia <= diaHasta; dia = dia.AddDays(1))
        {
            if (dia.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;

            for (var hora = EstudioApertura; hora + paso <= EstudioCierre; hora += paso)
            {
                var fechaHora = dia.Add(hora);
                if (fechaHora <= ahora) continue;
                if (ocupados.Contains(fechaHora)) continue;

                slots.Add(new SlotDisponible
                {
                    FechaHora   = fechaHora,
                    DuracionMin = tipo.DuracionMin,
                    Consultorio = tipo.Sector
                });
            }
        }

        return slots.OrderBy(s => s.FechaHora).ToList();
    }

    public int TomarTurnoEstudio(Paciente paciente, TipoEstudio tipo, DateTime fechaHora)
    {
        if (paciente is null || paciente.IdPaciente <= 0)
            throw new ArgumentException("Debe seleccionar un paciente válido.");
        if (tipo is null || tipo.IdTipoEstudio <= 0)
            throw new ArgumentException("Debe seleccionar un tipo de estudio válido.");
        if (fechaHora <= DateTime.Now)
            throw new ArgumentException("No se puede tomar un turno en el pasado.");

        if (_turnoDao.TipoEstudioTieneTurnoEn(tipo.IdTipoEstudio, fechaHora))
            throw new InvalidOperationException(
                "Ese horario ya fue ocupado por otro turno de estudio. Actualizá la disponibilidad.");

        if (_turnoDao.PacienteTieneTurnoEn(paciente.IdPaciente, fechaHora))
            throw new InvalidOperationException(
                "El paciente ya tiene otro turno asignado en ese mismo horario.");

        var turno = new Turno
        {
            Tipo        = TipoTurno.ESTUDIO,
            Paciente    = paciente,
            TipoEstudio = tipo,
            FechaHora   = fechaHora,
            Sector      = tipo.Sector,
            Estado      = EstadoTurno.PENDIENTE
        };

        return _turnoDao.Registrar(turno);
    }

    public List<Turno> ListarPorPaciente(int idPaciente) => _turnoDao.ListarPorPaciente(idPaciente);

    // CU-A-002: turnos de consultorio del paciente, pendientes, para hoy.
    public List<Turno> ListarTurnosParaAcreditar(int idPaciente)
    {
        if (idPaciente <= 0)
            throw new ArgumentException("Paciente inválido.");
        return _turnoDao.ListarPendientesConsultorioHoy(idPaciente);
    }

    // CU-B-002C: turnos de estudio del paciente, pendientes, para hoy.
    public List<Turno> ListarTurnosEstudioParaAcreditar(int idPaciente)
    {
        if (idPaciente <= 0)
            throw new ArgumentException("Paciente inválido.");
        return _turnoDao.ListarPendientesEstudioHoy(idPaciente);
    }

    // CU-A-002: acredita un turno de consultorio y lo encola.
    public int AcreditarTurno(int idTurno, ModalidadPago modalidad) =>
        Acreditar(idTurno, modalidad, TipoTurno.CONSULTORIO);

    // CU-B-002C: acredita un turno de estudio y lo encola.
    public int AcreditarTurnoEstudio(int idTurno, ModalidadPago modalidad) =>
        Acreditar(idTurno, modalidad, TipoTurno.ESTUDIO);

    // Acredita el turno (PENDIENTE -> PRESENTE + modalidad) y lo encola.
    // Devuelve el número de orden asignado en la cola del sector.
    private int Acreditar(int idTurno, ModalidadPago modalidad, TipoTurno tipoEsperado)
    {
        var turno = _turnoDao.BuscarPorId(idTurno)
            ?? throw new InvalidOperationException("El turno no existe.");

        if (turno.Tipo != tipoEsperado)
            throw new InvalidOperationException(
                tipoEsperado == TipoTurno.CONSULTORIO
                    ? "Este turno no es de consultorio."
                    : "Este turno no es de estudio.");
        if (turno.Estado != EstadoTurno.PENDIENTE)
            throw new InvalidOperationException(
                $"El turno no se puede acreditar porque está en estado {turno.Estado}.");
        if (turno.FechaHora.Date != DateTime.Today)
            throw new InvalidOperationException(
                "Solo se pueden acreditar turnos del día de hoy.");

        if (modalidad == ModalidadPago.OBRA_SOCIAL)
        {
            var paciente = _pacienteDao.BuscarPorId(turno.Paciente.IdPaciente);
            if (paciente is null || !paciente.TieneCobertura)
                throw new InvalidOperationException(
                    "El paciente no tiene una obra social activa: debe acreditarse como PARTICULAR.");
        }

        var sector = tipoEsperado == TipoTurno.ESTUDIO
            ? (turno.Sector ?? "Estudios")
            : (!string.IsNullOrWhiteSpace(turno.Consultorio)
                ? turno.Consultorio!
                : $"Consultorio {turno.Profesional?.Especialidad.Nombre}".Trim());

        return _turnoDao.AcreditarTurnoYEncolar(idTurno, modalidad, sector);
    }

    // DayOfWeek de .NET: Sunday=0..Saturday=6. Nuestro enum: Lunes=1..Domingo=7.
    private static DiaSemana ANuestroDia(DayOfWeek dow) =>
        (DiaSemana)(dow == DayOfWeek.Sunday ? 7 : (int)dow);
}
