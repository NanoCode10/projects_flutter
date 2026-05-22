using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class PacienteDAO
{
    private const string SqlSelectBase = @"
        SELECT pa.id_paciente, pa.numero_afiliado,
               p.id_persona, p.dni, p.nombre, p.apellido, p.telefono, p.email, p.fecha_nacimiento,
               os.id_obra_social, os.nombre AS obra_social_nombre, os.activo AS obra_social_activo
        FROM   paciente pa
        JOIN   persona p     ON p.id_persona = pa.id_persona
        LEFT JOIN obra_social os ON os.id_obra_social = pa.id_obra_social";

    public Paciente? BuscarPorDni(string dni)
    {
        const string sql = SqlSelectBase + " WHERE p.dni = @dni";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@dni", dni);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Paciente? BuscarPorId(int idPaciente)
    {
        const string sql = SqlSelectBase + " WHERE pa.id_paciente = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idPaciente);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public List<Paciente> ListarTodos()
    {
        const string sql = SqlSelectBase + " ORDER BY p.apellido, p.nombre";

        var lista = new List<Paciente>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<Paciente> BuscarPorTexto(string texto)
    {
        const string sql = SqlSelectBase + @"
            WHERE p.dni LIKE @q
               OR p.apellido LIKE @q
               OR p.nombre LIKE @q
            ORDER BY p.apellido, p.nombre";

        var lista = new List<Paciente>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@q", $"%{texto}%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public int Registrar(Paciente paciente)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            const string sqlPersona = @"
                INSERT INTO persona (dni, nombre, apellido, telefono, email, fecha_nacimiento)
                VALUES (@dni, @nombre, @apellido, @telefono, @email, @fecha_nac);
                SELECT LAST_INSERT_ID();";

            using (var cmdP = new MySqlCommand(sqlPersona, conn, tx))
            {
                cmdP.Parameters.AddWithValue("@dni",      paciente.Dni);
                cmdP.Parameters.AddWithValue("@nombre",   paciente.Nombre);
                cmdP.Parameters.AddWithValue("@apellido", paciente.Apellido);
                cmdP.Parameters.AddWithValue("@telefono", (object?)paciente.Telefono ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@email",    (object?)paciente.Email    ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@fecha_nac",(object?)paciente.FechaNacimiento ?? DBNull.Value);
                paciente.IdPersona = Convert.ToInt32(cmdP.ExecuteScalar());
            }

            const string sqlPaciente = @"
                INSERT INTO paciente (id_persona, id_obra_social, numero_afiliado)
                VALUES (@id_persona, @id_os, @num_afiliado);
                SELECT LAST_INSERT_ID();";

            using (var cmdPa = new MySqlCommand(sqlPaciente, conn, tx))
            {
                cmdPa.Parameters.AddWithValue("@id_persona",   paciente.IdPersona);
                cmdPa.Parameters.AddWithValue("@id_os",        (object?)paciente.ObraSocial?.IdObraSocial ?? DBNull.Value);
                cmdPa.Parameters.AddWithValue("@num_afiliado", (object?)paciente.NumeroAfiliado ?? DBNull.Value);
                paciente.IdPaciente = Convert.ToInt32(cmdPa.ExecuteScalar());
            }

            const string sqlHc = @"
                INSERT INTO historia_clinica (id_paciente)
                VALUES (@id_paciente);";

            using (var cmdHc = new MySqlCommand(sqlHc, conn, tx))
            {
                cmdHc.Parameters.AddWithValue("@id_paciente", paciente.IdPaciente);
                cmdHc.ExecuteNonQuery();
            }

            tx.Commit();
            return paciente.IdPaciente;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Actualizar(Paciente paciente)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            const string sqlPersona = @"
                UPDATE persona
                   SET dni = @dni,
                       nombre = @nombre,
                       apellido = @apellido,
                       telefono = @telefono,
                       email = @email,
                       fecha_nacimiento = @fecha_nac
                 WHERE id_persona = @id_persona";

            using (var cmdP = new MySqlCommand(sqlPersona, conn, tx))
            {
                cmdP.Parameters.AddWithValue("@dni",      paciente.Dni);
                cmdP.Parameters.AddWithValue("@nombre",   paciente.Nombre);
                cmdP.Parameters.AddWithValue("@apellido", paciente.Apellido);
                cmdP.Parameters.AddWithValue("@telefono", (object?)paciente.Telefono ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@email",    (object?)paciente.Email    ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@fecha_nac",(object?)paciente.FechaNacimiento ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@id_persona", paciente.IdPersona);
                cmdP.ExecuteNonQuery();
            }

            const string sqlPaciente = @"
                UPDATE paciente
                   SET id_obra_social = @id_os,
                       numero_afiliado = @num_afiliado
                 WHERE id_paciente = @id_paciente";

            using (var cmdPa = new MySqlCommand(sqlPaciente, conn, tx))
            {
                cmdPa.Parameters.AddWithValue("@id_os",        (object?)paciente.ObraSocial?.IdObraSocial ?? DBNull.Value);
                cmdPa.Parameters.AddWithValue("@num_afiliado", (object?)paciente.NumeroAfiliado ?? DBNull.Value);
                cmdPa.Parameters.AddWithValue("@id_paciente",  paciente.IdPaciente);
                cmdPa.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Eliminar(int idPaciente)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idPersona;
            using (var cmd = new MySqlCommand(
                "SELECT id_persona FROM paciente WHERE id_paciente = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPaciente);
                var res = cmd.ExecuteScalar();
                if (res is null) return;
                idPersona = Convert.ToInt32(res);
            }

            using (var cmd = new MySqlCommand(
                "DELETE FROM historia_clinica WHERE id_paciente = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPaciente);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new MySqlCommand(
                "DELETE FROM paciente WHERE id_paciente = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPaciente);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new MySqlCommand(
                "DELETE FROM persona WHERE id_persona = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idPersona);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    private static Paciente Mapear(MySqlDataReader r)
    {
        var paciente = new Paciente
        {
            IdPaciente       = r.GetInt32("id_paciente"),
            IdPersona        = r.GetInt32("id_persona"),
            Dni              = r.GetString("dni"),
            Nombre           = r.GetString("nombre"),
            Apellido         = r.GetString("apellido"),
            Telefono         = r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString("telefono"),
            Email            = r.IsDBNull(r.GetOrdinal("email"))    ? null : r.GetString("email"),
            FechaNacimiento  = r.IsDBNull(r.GetOrdinal("fecha_nacimiento")) ? null : r.GetDateTime("fecha_nacimiento"),
            NumeroAfiliado   = r.IsDBNull(r.GetOrdinal("numero_afiliado"))  ? null : r.GetString("numero_afiliado")
        };

        if (!r.IsDBNull(r.GetOrdinal("id_obra_social")))
        {
            paciente.ObraSocial = new ObraSocial
            {
                IdObraSocial = r.GetInt32("id_obra_social"),
                Nombre       = r.GetString("obra_social_nombre"),
                Activo       = r.GetBoolean("obra_social_activo")
            };
        }

        return paciente;
    }
}
