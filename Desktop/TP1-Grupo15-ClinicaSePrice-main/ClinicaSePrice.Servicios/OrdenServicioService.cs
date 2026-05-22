using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class OrdenServicioService
{
    private readonly OrdenServicioDAO _dao = new();

    // CU-B-002B: el médico genera una orden de estudio para un paciente de
    // guardia o internación y la deja encolada en el sector del estudio.
    // Devuelve el número de orden en la cola.
    public int Solicitar(OrdenServicio orden)
    {
        if (orden is null)
            throw new ArgumentException("Orden inválida.");
        if (orden.Paciente is null || orden.Paciente.IdPaciente <= 0)
            throw new ArgumentException("Debe seleccionar un paciente válido.");
        if (orden.TipoEstudio is null || orden.TipoEstudio.IdTipoEstudio <= 0)
            throw new ArgumentException("Debe seleccionar un tipo de estudio.");
        if (orden.ProfesionalSolicitante is null || orden.ProfesionalSolicitante.IdProfesional <= 0)
            throw new InvalidOperationException(
                "Tu usuario no tiene una ficha de profesional asociada; no podés solicitar estudios.");
        if (!Enum.IsDefined(typeof(SectorOrigen), orden.SectorOrigen))
            throw new ArgumentException("Sector de origen inválido.");
        if (string.IsNullOrWhiteSpace(orden.TipoEstudio.Sector))
            throw new InvalidOperationException("El tipo de estudio no tiene sector configurado.");

        // Validación de preparación previa: si el estudio requiere ayuno,
        // la preparación no puede quedar vacía.
        if (orden.TipoEstudio.RequiereAyuno && string.IsNullOrWhiteSpace(orden.Preparacion))
            throw new ArgumentException(
                "El estudio requiere ayuno: indicá la preparación previa del paciente.");

        orden.Ubicacion   = string.IsNullOrWhiteSpace(orden.Ubicacion)   ? null : orden.Ubicacion.Trim();
        orden.Preparacion = string.IsNullOrWhiteSpace(orden.Preparacion) ? null : orden.Preparacion.Trim();

        var (_, numeroOrden) = _dao.RegistrarYEncolar(orden, orden.TipoEstudio.Sector);
        return numeroOrden;
    }
}
