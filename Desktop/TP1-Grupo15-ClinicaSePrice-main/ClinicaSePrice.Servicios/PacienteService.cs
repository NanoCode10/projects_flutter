using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class PacienteService
{
    private readonly PacienteDAO _dao = new();

    public Paciente? BuscarPorDni(string dni) => _dao.BuscarPorDni(dni);

    public Paciente? BuscarPorId(int idPaciente) => _dao.BuscarPorId(idPaciente);

    public List<Paciente> ListarTodos() => _dao.ListarTodos();

    public List<Paciente> Buscar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? _dao.ListarTodos() : _dao.BuscarPorTexto(texto.Trim());

    public int Registrar(Paciente paciente)
    {
        Validar(paciente);
        if (_dao.BuscarPorDni(paciente.Dni) is not null)
            throw new InvalidOperationException($"Ya existe un paciente con DNI {paciente.Dni}.");
        return _dao.Registrar(paciente);
    }

    public void Actualizar(Paciente paciente)
    {
        Validar(paciente);
        if (paciente.IdPaciente <= 0 || paciente.IdPersona <= 0)
            throw new ArgumentException("Datos de identificación inválidos para actualizar.");

        var existente = _dao.BuscarPorDni(paciente.Dni);
        if (existente is not null && existente.IdPaciente != paciente.IdPaciente)
            throw new InvalidOperationException($"Ya existe otro paciente con DNI {paciente.Dni}.");

        _dao.Actualizar(paciente);
    }

    public void Eliminar(int idPaciente)
    {
        if (idPaciente <= 0)
            throw new ArgumentException("Id de paciente inválido.");
        _dao.Eliminar(idPaciente);
    }

    private static void Validar(Paciente paciente)
    {
        if (string.IsNullOrWhiteSpace(paciente.Dni))
            throw new ArgumentException("El DNI es obligatorio.");
        if (string.IsNullOrWhiteSpace(paciente.Nombre) || string.IsNullOrWhiteSpace(paciente.Apellido))
            throw new ArgumentException("Nombre y apellido son obligatorios.");
        Validaciones.ValidarDni(paciente.Dni);
        Validaciones.ValidarEmailOpcional(paciente.Email);
        Validaciones.ValidarTelefonoOpcional(paciente.Telefono);
    }
}
