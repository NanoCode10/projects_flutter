using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class InsumoDAO
{
    private const string SqlSelectBase = @"
        SELECT id_insumo, nombre, stock_actual, stock_minimo
        FROM   insumo";

    public Insumo? BuscarPorId(int id)
    {
        const string sql = SqlSelectBase + " WHERE id_insumo = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Insumo? BuscarPorNombre(string nombre)
    {
        const string sql = SqlSelectBase + " WHERE nombre = @n";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", nombre);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public List<Insumo> ListarTodos()
    {
        const string sql = SqlSelectBase + " ORDER BY nombre";

        var lista = new List<Insumo>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public List<Insumo> BuscarPorTexto(string texto)
    {
        const string sql = SqlSelectBase + " WHERE nombre LIKE @q ORDER BY nombre";

        var lista = new List<Insumo>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@q", $"%{texto}%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public int Registrar(Insumo i)
    {
        const string sql = @"
            INSERT INTO insumo (nombre, stock_actual, stock_minimo)
            VALUES (@nombre, @actual, @minimo);
            SELECT LAST_INSERT_ID();";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", i.Nombre);
        cmd.Parameters.AddWithValue("@actual", i.StockActual);
        cmd.Parameters.AddWithValue("@minimo", i.StockMinimo);
        i.IdInsumo = Convert.ToInt32(cmd.ExecuteScalar());
        return i.IdInsumo;
    }

    public void Actualizar(Insumo i)
    {
        const string sql = @"
            UPDATE insumo
               SET nombre = @nombre,
                   stock_actual = @actual,
                   stock_minimo = @minimo
             WHERE id_insumo = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", i.Nombre);
        cmd.Parameters.AddWithValue("@actual", i.StockActual);
        cmd.Parameters.AddWithValue("@minimo", i.StockMinimo);
        cmd.Parameters.AddWithValue("@id", i.IdInsumo);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand("DELETE FROM insumo WHERE id_insumo = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static Insumo Mapear(MySqlDataReader r) => new()
    {
        IdInsumo    = r.GetInt32("id_insumo"),
        Nombre      = r.GetString("nombre"),
        StockActual = r.GetInt32("stock_actual"),
        StockMinimo = r.GetInt32("stock_minimo")
    };
}
