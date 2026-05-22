using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class UsuarioDAO
{
    public bool ExisteUsername(string username)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM usuario WHERE username = @u", conn);
        cmd.Parameters.AddWithValue("@u", username);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // Autogestión: alta de paciente que se registra solo. Crea persona +
    // paciente + historia clínica + usuario (rol PACIENTE) en una
    // transacción. La contraseña ya viene hasheada desde el servicio.
    public int RegistrarPacienteConUsuario(Paciente paciente, string username, string passwordHash)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idPersona;
            using (var cmd = new MySqlCommand(@"
                INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
                VALUES (@dni, @nombre, @apellido, @telefono, @email, @fecha_nac);
                SELECT LAST_INSERT_ID();", conn, tx))
            {
                cmd.Parameters.AddWithValue("@dni",      paciente.Dni);
                cmd.Parameters.AddWithValue("@nombre",   paciente.Nombre);
                cmd.Parameters.AddWithValue("@apellido", paciente.Apellido);
                cmd.Parameters.AddWithValue("@telefono", (object?)paciente.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email",    (object?)paciente.Email    ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha_nac",(object?)paciente.FechaNacimiento ?? DBNull.Value);
                idPersona = Convert.ToInt32(cmd.ExecuteScalar());
            }

            int idPaciente;
            using (var cmd = new MySqlCommand(@"
                INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
                VALUES (@id_persona, @id_os, @num_afiliado);
                SELECT LAST_INSERT_ID();", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_persona",   idPersona);
                cmd.Parameters.AddWithValue("@id_os",        (object?)paciente.ObraSocial?.IdObraSocial ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@num_afiliado", (object?)paciente.NumeroAfiliado ?? DBNull.Value);
                idPaciente = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var cmd = new MySqlCommand(
                "INSERT INTO historia_clinica (id_paciente) VALUES (@id_pac)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac", idPaciente);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new MySqlCommand(@"
                INSERT INTO usuario (id_persona, id_rol, username, password_hash, activo)
                VALUES (@id_persona,
                        (SELECT id_rol FROM rol WHERE nombre = 'PACIENTE'),
                        @username, @hash, 1)", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_persona", idPersona);
                cmd.Parameters.AddWithValue("@username",   username);
                cmd.Parameters.AddWithValue("@hash",       passwordHash);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return idPaciente;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public Usuario? BuscarPorUsername(string username)
    {
        const string sql = @"
            SELECT u.id_usuario, u.username, u.password_hash, u.activo,
                   p.id_persona, p.dni, p.nombre, p.apellido, p.telefono, p.email,
                   r.id_rol, r.nombre AS rol_nombre
            FROM   usuario u
            JOIN   persona p ON p.id_persona = u.id_persona
            JOIN   rol     r ON r.id_rol     = u.id_rol
            WHERE  u.username = @username
              AND  u.activo   = 1";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@username", username);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new Usuario
        {
            IdUsuario    = reader.GetInt32("id_usuario"),
            Username     = reader.GetString("username"),
            PasswordHash = reader.GetString("password_hash"),
            Activo       = reader.GetBoolean("activo"),
            Persona = new Persona
            {
                IdPersona = reader.GetInt32("id_persona"),
                Dni       = reader.GetString("dni"),
                Nombre    = reader.GetString("nombre"),
                Apellido  = reader.GetString("apellido"),
                Telefono  = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString("telefono"),
                Email     = reader.IsDBNull(reader.GetOrdinal("email"))    ? null : reader.GetString("email")
            },
            Rol = new Rol
            {
                IdRol  = reader.GetInt32("id_rol"),
                Nombre = reader.GetString("rol_nombre")
            }
        };
    }
}
