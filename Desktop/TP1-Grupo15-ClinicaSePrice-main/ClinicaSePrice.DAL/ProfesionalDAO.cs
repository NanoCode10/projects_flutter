using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class ProfesionalDAO
{
    private const string SqlSelectBase = @"
        SELECT pr.id_profesional, pr.matricula, pr.activo,
               p.id_persona, p.dni, p.nombre, p.apellido, p.telefono, p.email, p.fecha_nacimiento,
               e.id_especialidad, e.nombre AS especialidad_nombre
        FROM   profesional pr
        JOIN   persona p       ON p.id_persona = pr.id_persona
        JOIN   especialidad e  ON e.id_especialidad = pr.id_especialidad";

    public Profesional? BuscarPorId(int idProfesional)
    {
        const string sql = SqlSelectBase + " WHERE pr.id_profesional = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idProfesional);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Profesional? BuscarPorIdPersona(int idPersona)
    {
        const string sql = SqlSelectBase + " WHERE p.id_persona = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idPersona);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Profesional? BuscarPorDni(string dni)
    {
        const string sql = SqlSelectBase + " WHERE p.dni = @dni";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@dni", dni);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Profesional? BuscarPorMatricula(string matricula)
    {
        const string sql = SqlSelectBase + " WHERE pr.matricula = @mat";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@mat", matricula);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public List<Profesional> ListarTodos()
    {
        const string sql = SqlSelectBase + " ORDER BY p.apellido, p.nombre";

        var lista = new List<Profesional>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<Profesional> ListarActivosPorEspecialidad(int idEspecialidad)
    {
        const string sql = SqlSelectBase + @"
            WHERE pr.activo = 1 AND pr.id_especialidad = @id_esp
            ORDER BY p.apellido, p.nombre";

        var lista = new List<Profesional>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_esp", idEspecialidad);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<Profesional> BuscarPorTexto(string texto)
    {
        const string sql = SqlSelectBase + @"
            WHERE p.dni LIKE @q
               OR p.apellido LIKE @q
               OR p.nombre LIKE @q
               OR pr.matricula LIKE @q
               OR e.nombre LIKE @q
            ORDER BY p.apellido, p.nombre";

        var lista = new List<Profesional>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@q", $"%{texto}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public int Registrar(Profesional profesional)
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
                cmdP.Parameters.AddWithValue("@dni",      profesional.Dni);
                cmdP.Parameters.AddWithValue("@nombre",   profesional.Nombre);
                cmdP.Parameters.AddWithValue("@apellido", profesional.Apellido);
                cmdP.Parameters.AddWithValue("@telefono", (object?)profesional.Telefono ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@email",    (object?)profesional.Email    ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@fecha_nac",(object?)profesional.FechaNacimiento ?? DBNull.Value);
                profesional.IdPersona = Convert.ToInt32(cmdP.ExecuteScalar());
            }

            const string sqlProf = @"
                INSERT INTO profesional (id_persona, id_especialidad, matricula, activo)
                VALUES (@id_persona, @id_esp, @matricula, @activo);
                SELECT LAST_INSERT_ID();";

            using (var cmdPr = new MySqlCommand(sqlProf, conn, tx))
            {
                cmdPr.Parameters.AddWithValue("@id_persona", profesional.IdPersona);
                cmdPr.Parameters.AddWithValue("@id_esp",     profesional.Especialidad.IdEspecialidad);
                cmdPr.Parameters.AddWithValue("@matricula",  profesional.Matricula);
                cmdPr.Parameters.AddWithValue("@activo",     profesional.Activo ? 1 : 0);
                profesional.IdProfesional = Convert.ToInt32(cmdPr.ExecuteScalar());
            }

            tx.Commit();
            return profesional.IdProfesional;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void Actualizar(Profesional profesional)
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
                cmdP.Parameters.AddWithValue("@dni",      profesional.Dni);
                cmdP.Parameters.AddWithValue("@nombre",   profesional.Nombre);
                cmdP.Parameters.AddWithValue("@apellido", profesional.Apellido);
                cmdP.Parameters.AddWithValue("@telefono", (object?)profesional.Telefono ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@email",    (object?)profesional.Email    ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@fecha_nac",(object?)profesional.FechaNacimiento ?? DBNull.Value);
                cmdP.Parameters.AddWithValue("@id_persona", profesional.IdPersona);
                cmdP.ExecuteNonQuery();
            }

            const string sqlProf = @"
                UPDATE profesional
                   SET id_especialidad = @id_esp,
                       matricula = @matricula,
                       activo = @activo
                 WHERE id_profesional = @id_profesional";

            using (var cmdPr = new MySqlCommand(sqlProf, conn, tx))
            {
                cmdPr.Parameters.AddWithValue("@id_esp",        profesional.Especialidad.IdEspecialidad);
                cmdPr.Parameters.AddWithValue("@matricula",     profesional.Matricula);
                cmdPr.Parameters.AddWithValue("@activo",        profesional.Activo ? 1 : 0);
                cmdPr.Parameters.AddWithValue("@id_profesional", profesional.IdProfesional);
                cmdPr.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void CambiarEstado(int idProfesional, bool activo)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "UPDATE profesional SET activo = @activo WHERE id_profesional = @id", conn);
        cmd.Parameters.AddWithValue("@activo", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", idProfesional);
        cmd.ExecuteNonQuery();
    }

    private static Profesional Mapear(MySqlDataReader r) => new()
    {
        IdProfesional   = r.GetInt32("id_profesional"),
        IdPersona       = r.GetInt32("id_persona"),
        Dni             = r.GetString("dni"),
        Nombre          = r.GetString("nombre"),
        Apellido        = r.GetString("apellido"),
        Telefono        = r.IsDBNull(r.GetOrdinal("telefono")) ? null : r.GetString("telefono"),
        Email           = r.IsDBNull(r.GetOrdinal("email"))    ? null : r.GetString("email"),
        FechaNacimiento = r.IsDBNull(r.GetOrdinal("fecha_nacimiento")) ? null : r.GetDateTime("fecha_nacimiento"),
        Matricula       = r.GetString("matricula"),
        Activo          = r.GetBoolean("activo"),
        Especialidad    = new Especialidad
        {
            IdEspecialidad = r.GetInt32("id_especialidad"),
            Nombre         = r.GetString("especialidad_nombre")
        }
    };
}
