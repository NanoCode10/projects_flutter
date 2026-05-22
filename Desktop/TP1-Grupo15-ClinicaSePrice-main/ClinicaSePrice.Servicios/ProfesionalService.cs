using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class ProfesionalService
{
    private readonly ProfesionalDAO _dao = new();

    public Profesional? BuscarPorId(int id) => _dao.BuscarPorId(id);

    public Profesional? BuscarPorIdPersona(int idPersona) => _dao.BuscarPorIdPersona(idPersona);

    public List<Profesional> ListarTodos() => _dao.ListarTodos();

    public List<Profesional> ListarActivosPorEspecialidad(int idEspecialidad) =>
        _dao.ListarActivosPorEspecialidad(idEspecialidad);

    public List<Profesional> Buscar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? _dao.ListarTodos() : _dao.BuscarPorTexto(texto.Trim());

    public int Registrar(Profesional profesional)
    {
        Validar(profesional);

        if (_dao.BuscarPorDni(profesional.Dni) is not null)
            throw new InvalidOperationException($"Ya existe un profesional con DNI {profesional.Dni}.");
        if (_dao.BuscarPorMatricula(profesional.Matricula) is not null)
            throw new InvalidOperationException($"Ya existe un profesional con matrícula {profesional.Matricula}.");

        return _dao.Registrar(profesional);
    }

    public void Actualizar(Profesional profesional)
    {
        Validar(profesional);
        if (profesional.IdProfesional <= 0 || profesional.IdPersona <= 0)
            throw new ArgumentException("Datos de identificación inválidos para actualizar.");

        var porDni = _dao.BuscarPorDni(profesional.Dni);
        if (porDni is not null && porDni.IdProfesional != profesional.IdProfesional)
            throw new InvalidOperationException($"Ya existe otro profesional con DNI {profesional.Dni}.");

        var porMat = _dao.BuscarPorMatricula(profesional.Matricula);
        if (porMat is not null && porMat.IdProfesional != profesional.IdProfesional)
            throw new InvalidOperationException($"Ya existe otro profesional con matrícula {profesional.Matricula}.");

        _dao.Actualizar(profesional);
    }

    public void CambiarEstado(int idProfesional, bool activo)
    {
        if (idProfesional <= 0)
            throw new ArgumentException("Id de profesional inválido.");
        _dao.CambiarEstado(idProfesional, activo);
    }

    private static void Validar(Profesional p)
    {
        if (string.IsNullOrWhiteSpace(p.Dni))
            throw new ArgumentException("El DNI es obligatorio.");
        if (string.IsNullOrWhiteSpace(p.Nombre) || string.IsNullOrWhiteSpace(p.Apellido))
            throw new ArgumentException("Nombre y apellido son obligatorios.");
        if (string.IsNullOrWhiteSpace(p.Matricula))
            throw new ArgumentException("La matrícula es obligatoria.");
        if (p.Especialidad is null || p.Especialidad.IdEspecialidad <= 0)
            throw new ArgumentException("Debe seleccionar una especialidad.");
        Validaciones.ValidarDni(p.Dni);
        Validaciones.ValidarEmailOpcional(p.Email);
        Validaciones.ValidarTelefonoOpcional(p.Telefono);
    }
}
