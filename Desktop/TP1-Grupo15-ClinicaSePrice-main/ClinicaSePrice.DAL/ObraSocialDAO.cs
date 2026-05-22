using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class ObraSocialDAO
{
    private const string SqlSelectBase =
        "SELECT id_obra_social, nombre, activo FROM obra_social";

    public List<ObraSocial> ListarActivas()
    {
        var lista = new List<ObraSocial>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            SqlSelectBase + " WHERE activo = 1 ORDER BY nombre", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<ObraSocial> ListarTodas()
    {
        var lista = new List<ObraSocial>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(SqlSelectBase + " ORDER BY nombre", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<ObraSocial> BuscarPorTexto(string texto)
    {
        var lista = new List<ObraSocial>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            SqlSelectBase + " WHERE nombre LIKE @q ORDER BY nombre", conn);
        cmd.Parameters.AddWithValue("@q", $"%{texto}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public ObraSocial? BuscarPorNombre(string nombre)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(SqlSelectBase + " WHERE nombre = @n", conn);
        cmd.Parameters.AddWithValue("@n", nombre);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public int Registrar(ObraSocial os)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(@"
            INSERT INTO obra_social (nombre, activo) VALUES (@n, @a);
            SELECT LAST_INSERT_ID();", conn);
        cmd.Parameters.AddWithValue("@n", os.Nombre);
        cmd.Parameters.AddWithValue("@a", os.Activo ? 1 : 0);
        os.IdObraSocial = Convert.ToInt32(cmd.ExecuteScalar());
        return os.IdObraSocial;
    }

    public void Actualizar(ObraSocial os)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "UPDATE obra_social SET nombre = @n, activo = @a WHERE id_obra_social = @id", conn);
        cmd.Parameters.AddWithValue("@n", os.Nombre);
        cmd.Parameters.AddWithValue("@a", os.Activo ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", os.IdObraSocial);
        cmd.ExecuteNonQuery();
    }

    public void CambiarEstado(int idObraSocial, bool activo)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "UPDATE obra_social SET activo = @a WHERE id_obra_social = @id", conn);
        cmd.Parameters.AddWithValue("@a", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", idObraSocial);
        cmd.ExecuteNonQuery();
    }

    private static ObraSocial Mapear(MySqlDataReader r) => new()
    {
        IdObraSocial = r.GetInt32("id_obra_social"),
        Nombre       = r.GetString("nombre"),
        Activo       = r.GetBoolean("activo")
    };
}
