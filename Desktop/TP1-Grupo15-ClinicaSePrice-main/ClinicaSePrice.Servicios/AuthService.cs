using System.Security.Cryptography;
using System.Text;
using ClinicaSePrice.DAL;
using ClinicaSePrice.Entidades;

namespace ClinicaSePrice.Servicios;

public class AuthService
{
    private readonly UsuarioDAO _usuarioDao = new();

    public Usuario? Autenticar(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return null;

        var usuario = _usuarioDao.BuscarPorUsername(username);
        if (usuario is null) return null;

        var hashIngresado = HashSha256(password);
        return string.Equals(hashIngresado, usuario.PasswordHash, StringComparison.OrdinalIgnoreCase)
            ? usuario
            : null;
    }

    public static string HashSha256(string texto)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
