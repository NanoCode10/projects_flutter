using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class TipoEstudioDAO
{
    private const string SqlSelectBase = @"
        SELECT id_tipo_estudio, nombre, sector, requiere_ayuno,
               preparacion_previa, duracion_min
        FROM   tipo_estudio";

    public TipoEstudio? BuscarPorId(int id)
    {
        const string sql = SqlSelectBase + " WHERE id_tipo_estudio = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public TipoEstudio? BuscarPorNombre(string nombre)
    {
        const string sql = SqlSelectBase + " WHERE nombre = @n";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", nombre);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public List<TipoEstudio> ListarTodos()
    {
        const string sql = SqlSelectBase + " ORDER BY sector, nombre";

        var lista = new List<TipoEstudio>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<TipoEstudio> BuscarPorTexto(string texto)
    {
        const string sql = SqlSelectBase + @"
            WHERE nombre LIKE @q OR sector LIKE @q
            ORDER BY sector, nombre";

        var lista = new List<TipoEstudio>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@q", $"%{texto}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<string> ListarSectores()
    {
        const string sql = "SELECT DISTINCT sector FROM tipo_estudio ORDER BY sector";

        var lista = new List<string>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(reader.GetString("sector"));
        return lista;
    }

    public int Registrar(TipoEstudio t)
    {
        const string sql = @"
            INSERT INTO tipo_estudio
                (nombre, sector, requiere_ayuno, preparacion_previa, duracion_min)
            VALUES
                (@nombre, @sector, @ayuno, @prep, @dur);
            SELECT LAST_INSERT_ID();";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        AgregarParametros(cmd, t);
        t.IdTipoEstudio = Convert.ToInt32(cmd.ExecuteScalar());
        return t.IdTipoEstudio;
    }

    public void Actualizar(TipoEstudio t)
    {
        const string sql = @"
            UPDATE tipo_estudio
               SET nombre = @nombre,
                   sector = @sector,
                   requiere_ayuno = @ayuno,
                   preparacion_previa = @prep,
                   duracion_min = @dur
             WHERE id_tipo_estudio = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        AgregarParametros(cmd, t);
        cmd.Parameters.AddWithValue("@id", t.IdTipoEstudio);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "DELETE FROM tipo_estudio WHERE id_tipo_estudio = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void AgregarParametros(MySqlCommand cmd, TipoEstudio t)
    {
        cmd.Parameters.AddWithValue("@nombre", t.Nombre);
        cmd.Parameters.AddWithValue("@sector", t.Sector);
        cmd.Parameters.AddWithValue("@ayuno",  t.RequiereAyuno ? 1 : 0);
        cmd.Parameters.AddWithValue("@prep",   (object?)t.PreparacionPrevia ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dur",    t.DuracionMin);
    }

    private static TipoEstudio Mapear(MySqlDataReader r) => new()
    {
        IdTipoEstudio     = r.GetInt32("id_tipo_estudio"),
        Nombre            = r.GetString("nombre"),
        Sector            = r.GetString("sector"),
        RequiereAyuno     = r.GetBoolean("requiere_ayuno"),
        PreparacionPrevia = r.IsDBNull(r.GetOrdinal("preparacion_previa")) ? null : r.GetString("preparacion_previa"),
        DuracionMin       = r.GetInt32("duracion_min")
    };
}
