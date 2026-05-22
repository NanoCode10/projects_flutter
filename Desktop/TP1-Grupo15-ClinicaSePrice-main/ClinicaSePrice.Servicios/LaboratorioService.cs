using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class LaboratorioService
{
    private readonly ColaEsperaDAO _colaDao = new();

    // No hay tabla de capacidad por sector en el esquema: tope diario fijo
    // razonable por sector para "validar cupos" del CU-B-002A.
    private const int CupoDiarioPorSector = 50;

    // CU-B-002A: ingresa a la cola a un paciente que llega sin turno.
    // Devuelve el número de orden asignado.
    public int IngresarSinTurno(Paciente paciente, TipoEstudio tipo)
    {
        if (paciente is null || paciente.IdPaciente <= 0)
            throw new ArgumentException("Debe seleccionar un paciente válido.");
        if (tipo is null || tipo.IdTipoEstudio <= 0)
            throw new ArgumentException("Debe seleccionar un tipo de estudio.");
        if (string.IsNullOrWhiteSpace(tipo.Sector))
            throw new InvalidOperationException("El tipo de estudio no tiene sector configurado.");

        var enCola = _colaDao.ContarEnColaHoy(tipo.Sector);
        if (enCola >= CupoDiarioPorSector)
            throw new InvalidOperationException(
                $"Se alcanzó el cupo diario del sector '{tipo.Sector}' ({CupoDiarioPorSector}).");

        return _colaDao.EncolarSinTurno(paciente.IdPaciente, tipo.Sector);
    }
}
