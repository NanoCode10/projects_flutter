using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class ColaEsperaDAO
{
    private const string EstadosActivos = "'EN_ESPERA','LLAMADO','EN_ATENCION'";

    private const string SqlSelectBase = @"
        SELECT c.id_cola, c.id_turno, c.id_orden, c.sector, c.numero_orden,
               c.estado, c.fecha_ingreso,
               pa.id_paciente, pe.dni, pe.nombre, pe.apellido
        FROM   cola_espera c
        JOIN   paciente pa ON pa.id_paciente = c.id_paciente
        JOIN   persona  pe ON pe.id_persona  = pa.id_persona";

    public List<string> ListarSectoresActivos()
    {
        var sql = $@"
            SELECT DISTINCT sector
            FROM   cola_espera
            WHERE  estado IN ({EstadosActivos})
              AND  DATE(fecha_ingreso) = CURDATE()
            ORDER BY sector";

        var lista = new List<string>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(reader.GetString("sector"));
        return lista;
    }

    public List<ColaEspera> ListarPorSector(string sector)
    {
        var sql = SqlSelectBase + $@"
            WHERE c.sector = @sector
              AND c.estado IN ({EstadosActivos})
              AND DATE(c.fecha_ingreso) = CURDATE()
            ORDER BY c.numero_orden";

        var lista = new List<ColaEspera>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@sector", sector);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public ColaEspera? ProximoEnEspera(string sector)
    {
        var sql = SqlSelectBase + @"
            WHERE c.sector = @sector
              AND c.estado = 'EN_ESPERA'
              AND DATE(c.fecha_ingreso) = CURDATE()
            ORDER BY c.numero_orden
            LIMIT 1";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@sector", sector);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public ColaEspera? BuscarPorId(int idCola)
    {
        var sql = SqlSelectBase + " WHERE c.id_cola = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idCola);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public void CambiarEstado(int idCola, EstadoCola estado)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "UPDATE cola_espera SET estado = @e WHERE id_cola = @id", conn);
        cmd.Parameters.AddWithValue("@e", estado.ToString());
        cmd.Parameters.AddWithValue("@id", idCola);
        cmd.ExecuteNonQuery();
    }

    public int ContarEnColaHoy(string sector)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(@"
            SELECT COUNT(*) FROM cola_espera
            WHERE sector = @s AND DATE(fecha_ingreso) = CURDATE()", conn);
        cmd.Parameters.AddWithValue("@s", sector);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    // CU-B-002A: encola un paciente que llega SIN turno (id_turno NULL).
    // Calcula el número de orden por sector/día. Devuelve ese número.
    public int EncolarSinTurno(int idPaciente, string sector)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            int numeroOrden;
            using (var cmd = new MySqlCommand(@"
                SELECT COALESCE(MAX(numero_orden), 0) + 1
                FROM   cola_espera
                WHERE  sector = @sector
                  AND  DATE(fecha_ingreso) = CURDATE()", conn, tx))
            {
                cmd.Parameters.AddWithValue("@sector", sector);
                numeroOrden = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (var cmd = new MySqlCommand(@"
                INSERT INTO cola_espera
                    (id_paciente, id_turno, sector, numero_orden, estado)
                VALUES
                    (@id_pac, NULL, @sector, @num, 'EN_ESPERA')", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac", idPaciente);
                cmd.Parameters.AddWithValue("@sector", sector);
                cmd.Parameters.AddWithValue("@num", numeroOrden);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return numeroOrden;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // Marca la entrada AUSENTE y, si tiene turno asociado, el turno también. Atómico.
    public void MarcarAusente(int idCola)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            int? idTurno;
            using (var cmd = new MySqlCommand(
                "SELECT id_turno FROM cola_espera WHERE id_cola = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCola);
                var res = cmd.ExecuteScalar();
                idTurno = res is null or DBNull ? null : Convert.ToInt32(res);
            }

            using (var cmd = new MySqlCommand(
                "UPDATE cola_espera SET estado = 'AUSENTE' WHERE id_cola = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCola);
                cmd.ExecuteNonQuery();
            }

            if (idTurno is int it)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE turno SET estado = 'AUSENTE' WHERE id_turno = @t", conn, tx);
                cmd.Parameters.AddWithValue("@t", it);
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

    private static ColaEspera Mapear(MySqlDataReader r) => new()
    {
        IdCola       = r.GetInt32("id_cola"),
        IdTurno      = r.IsDBNull(r.GetOrdinal("id_turno")) ? null : r.GetInt32("id_turno"),
        IdOrden      = r.IsDBNull(r.GetOrdinal("id_orden")) ? null : r.GetInt32("id_orden"),
        Sector       = r.GetString("sector"),
        NumeroOrden  = r.GetInt32("numero_orden"),
        Estado       = Enum.Parse<EstadoCola>(r.GetString("estado")),
        FechaIngreso = r.GetDateTime("fecha_ingreso"),
        Paciente = new Paciente
        {
            IdPaciente = r.GetInt32("id_paciente"),
            Dni        = r.GetString("dni"),
            Nombre     = r.GetString("nombre"),
            Apellido   = r.GetString("apellido")
        }
    };
}
