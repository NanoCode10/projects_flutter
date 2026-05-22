using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class HistoriaClinicaService
{
    private readonly HistoriaClinicaDAO _dao = new();

    // Devuelve la HC del paciente (la abre si todavía no existe).
    public HistoriaClinica ObtenerHistoria(int idPaciente)
    {
        if (idPaciente <= 0)
            throw new ArgumentException("Paciente inválido.");

        _dao.ObtenerOCrearIdHistoria(idPaciente);
        return _dao.BuscarPorPaciente(idPaciente)
            ?? throw new InvalidOperationException("No se pudo obtener la historia clínica.");
    }

    // CU-A-003: registra la atención del médico. Si viene de un turno/cola,
    // marca el turno ATENDIDO y la cola FINALIZADO en la misma transacción.
    public int RegistrarAtencion(int idPaciente, int idProfesional,
        string? sintomas, string? diagnostico, string? tratamiento, string? observaciones,
        int? idTurno = null, int? idCola = null)
    {
        if (idPaciente <= 0)
            throw new ArgumentException("Paciente inválido.");
        if (idProfesional <= 0)
            throw new ArgumentException("Profesional inválido.");
        if (string.IsNullOrWhiteSpace(sintomas) && string.IsNullOrWhiteSpace(diagnostico))
            throw new ArgumentException("Cargá al menos los síntomas o el diagnóstico.");

        var idHistoria = _dao.ObtenerOCrearIdHistoria(idPaciente);

        var entrada = new EntradaHC
        {
            IdHistoria    = idHistoria,
            Profesional   = new Profesional { IdProfesional = idProfesional },
            Sintomas      = Limpiar(sintomas),
            Diagnostico   = Limpiar(diagnostico),
            Tratamiento   = Limpiar(tratamiento),
            Observaciones = Limpiar(observaciones)
        };

        return _dao.RegistrarAtencion(entrada, idTurno, idCola);
    }

    private static string? Limpiar(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
