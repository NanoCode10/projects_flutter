using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class EspecialidadDAO
{
    public List<Especialidad> ListarTodas()
    {
        const string sql = @"
            SELECT id_especialidad, nombre
            FROM   especialidad
            ORDER BY nombre";

        var lista = new List<Especialidad>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Especialidad
            {
                IdEspecialidad = reader.GetInt32("id_especialidad"),
                Nombre         = reader.GetString("nombre")
            });
        }
        return lista;
    }
}
