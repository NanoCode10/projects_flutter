using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class AgendaService
{
    private readonly AgendaDAO _dao = new();

    public List<Agenda> ListarPorProfesional(int idProfesional) =>
        _dao.ListarPorProfesional(idProfesional);

    public int Registrar(Agenda agenda)
    {
        Validar(agenda);
        VerificarSuperposicion(agenda);
        return _dao.Registrar(agenda);
    }

    public void Actualizar(Agenda agenda)
    {
        if (agenda.IdAgenda <= 0)
            throw new ArgumentException("Id de bloque inválido.");
        Validar(agenda);
        VerificarSuperposicion(agenda);
        _dao.Actualizar(agenda);
    }

    public void Eliminar(int idAgenda)
    {
        if (idAgenda <= 0)
            throw new ArgumentException("Id de bloque inválido.");
        _dao.Eliminar(idAgenda);
    }

    private static void Validar(Agenda a)
    {
        if (a.IdProfesional <= 0)
            throw new ArgumentException("Debe seleccionar un profesional.");
        if (!Enum.IsDefined(typeof(DiaSemana), a.DiaSemana))
            throw new ArgumentException("Día de la semana inválido.");
        if (a.HoraInicio >= a.HoraFin)
            throw new ArgumentException("La hora de inicio debe ser anterior a la hora de fin.");
        if (a.DuracionTurnoMin <= 0)
            throw new ArgumentException("La duración del turno debe ser mayor a 0 minutos.");

        var minutosBloque = (a.HoraFin - a.HoraInicio).TotalMinutes;
        if (a.DuracionTurnoMin > minutosBloque)
            throw new ArgumentException(
                $"La duración del turno ({a.DuracionTurnoMin} min) no puede ser mayor que el bloque ({minutosBloque:0} min).");
    }

    private void VerificarSuperposicion(Agenda a)
    {
        var mismoDia = _dao.ListarPorProfesional(a.IdProfesional)
            .Where(b => b.DiaSemana == a.DiaSemana && b.IdAgenda != a.IdAgenda);

        // dos rangos [ini,fin) se superponen si  a.ini < b.fin  &&  b.ini < a.fin
        var choque = mismoDia.FirstOrDefault(b =>
            a.HoraInicio < b.HoraFin && b.HoraInicio < a.HoraFin);

        if (choque is not null)
            throw new InvalidOperationException(
                $"El bloque se superpone con otro existente el día {a.DiaNombre} ({choque.Rango}).");
    }
}
