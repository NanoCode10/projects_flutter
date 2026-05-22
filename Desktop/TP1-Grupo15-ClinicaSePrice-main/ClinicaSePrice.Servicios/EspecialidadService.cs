using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class EspecialidadService
{
    private readonly EspecialidadDAO _dao = new();

    public List<Especialidad> ListarTodas() => _dao.ListarTodas();
}
