using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

// Autogestión del paciente: se registra solo desde la pantalla de login.
public class AutogestionService
{
    private readonly UsuarioDAO   _usuarioDao  = new();
    private readonly PacienteDAO  _pacienteDao = new();

    public int RegistrarPaciente(Paciente paciente, string username, string password)
    {
        if (string.IsNullOrWhiteSpace(paciente.Nombre) || string.IsNullOrWhiteSpace(paciente.Apellido))
            throw new ArgumentException("Nombre y apellido son obligatorios.");
        Validaciones.ValidarDni(paciente.Dni);
        Validaciones.ValidarEmailOpcional(paciente.Email);
        Validaciones.ValidarTelefonoOpcional(paciente.Telefono);

        username = (username ?? "").Trim();
        if (username.Length < 4)
            throw new ArgumentException("El usuario debe tener al menos 4 caracteres.");
        if (username.Contains(' '))
            throw new ArgumentException("El usuario no puede contener espacios.");
        if (string.IsNullOrEmpty(password) || password.Length < 6)
            throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");

        if (_pacienteDao.BuscarPorDni(paciente.Dni) is not null)
            throw new InvalidOperationException(
                $"Ya existe un paciente registrado con DNI {paciente.Dni}.");
        if (_usuarioDao.ExisteUsername(username))
            throw new InvalidOperationException(
                $"El nombre de usuario '{username}' ya está en uso.");

        var hash = AuthService.HashSha256(password);
        return _usuarioDao.RegistrarPacienteConUsuario(paciente, username, hash);
    }
}
