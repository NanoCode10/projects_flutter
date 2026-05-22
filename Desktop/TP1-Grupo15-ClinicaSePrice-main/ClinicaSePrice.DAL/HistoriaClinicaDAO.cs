using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class HistoriaClinicaDAO
{
    // Devuelve el id_historia del paciente; si no existe la abre.
    public int ObtenerOCrearIdHistoria(int idPaciente)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        using (var cmd = new MySqlCommand(
            "SELECT id_historia FROM historia_clinica WHERE id_paciente = @p", conn))
        {
            cmd.Parameters.AddWithValue("@p", idPaciente);
            var res = cmd.ExecuteScalar();
            if (res is not null)
                return Convert.ToInt32(res);
        }

        using (var cmd = new MySqlCommand(@"
            INSERT INTO historia_clinica (id_paciente) VALUES (@p);
            SELECT LAST_INSERT_ID();", conn))
        {
            cmd.Parameters.AddWithValue("@p", idPaciente);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }

    public HistoriaClinica? BuscarPorPaciente(int idPaciente)
    {
        const string sqlHc = @"
            SELECT hc.id_historia, hc.fecha_apertura,
                   pa.id_paciente, pe.dni, pe.nombre, pe.apellido
            FROM   historia_clinica hc
            JOIN   paciente pa ON pa.id_paciente = hc.id_paciente
            JOIN   persona  pe ON pe.id_persona  = pa.id_persona
            WHERE  hc.id_paciente = @p";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();

        HistoriaClinica historia;
        using (var cmd = new MySqlCommand(sqlHc, conn))
        {
            cmd.Parameters.AddWithValue("@p", idPaciente);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            historia = new HistoriaClinica
            {
                IdHistoria    = r.GetInt32("id_historia"),
                FechaApertura = r.GetDateTime("fecha_apertura"),
                Paciente = new Paciente
                {
                    IdPaciente = r.GetInt32("id_paciente"),
                    Dni        = r.GetString("dni"),
                    Nombre     = r.GetString("nombre"),
                    Apellido   = r.GetString("apellido")
                }
            };
        }

        const string sqlEntradas = @"
            SELECT eh.id_entrada, eh.id_historia, eh.id_turno, eh.fecha_hora,
                   eh.sintomas, eh.diagnostico, eh.tratamiento, eh.observaciones,
                   pr.id_profesional, pe.nombre AS prof_nombre, pe.apellido AS prof_apellido,
                   es.nombre AS especialidad
            FROM   entrada_hc eh
            JOIN   profesional pr ON pr.id_profesional = eh.id_profesional
            JOIN   persona pe     ON pe.id_persona = pr.id_persona
            JOIN   especialidad es ON es.id_especialidad = pr.id_especialidad
            WHERE  eh.id_historia = @h
            ORDER BY eh.fecha_hora DESC";

        using (var cmd = new MySqlCommand(sqlEntradas, conn))
        {
            cmd.Parameters.AddWithValue("@h", historia.IdHistoria);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                historia.Entradas.Add(new EntradaHC
                {
                    IdEntrada     = r.GetInt32("id_entrada"),
                    IdHistoria    = r.GetInt32("id_historia"),
                    IdTurno       = r.IsDBNull(r.GetOrdinal("id_turno")) ? null : r.GetInt32("id_turno"),
                    FechaHora     = r.GetDateTime("fecha_hora"),
                    Sintomas      = r.IsDBNull(r.GetOrdinal("sintomas"))      ? null : r.GetString("sintomas"),
                    Diagnostico   = r.IsDBNull(r.GetOrdinal("diagnostico"))   ? null : r.GetString("diagnostico"),
                    Tratamiento   = r.IsDBNull(r.GetOrdinal("tratamiento"))   ? null : r.GetString("tratamiento"),
                    Observaciones = r.IsDBNull(r.GetOrdinal("observaciones")) ? null : r.GetString("observaciones"),
                    Profesional = new Profesional
                    {
                        IdProfesional = r.GetInt32("id_profesional"),
                        Nombre        = r.GetString("prof_nombre"),
                        Apellido      = r.GetString("prof_apellido"),
                        Especialidad  = new Especialidad { Nombre = r.GetString("especialidad") }
                    }
                });
            }
        }

        return historia;
    }

    // Registra la atención: INSERT entrada_hc + (si corresponde) turno->ATENDIDO
    // + cola->FINALIZADO. Operación atómica.
    public int RegistrarAtencion(EntradaHC entrada, int? idTurno, int? idCola)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idEntrada;
            using (var cmd = new MySqlCommand(@"
                INSERT INTO entrada_hc
                    (id_historia, id_profesional, id_turno,
                     sintomas, diagnostico, tratamiento, observaciones)
                VALUES
                    (@h, @prof, @turno, @sin, @diag, @trat, @obs);
                SELECT LAST_INSERT_ID();", conn, tx))
            {
                cmd.Parameters.AddWithValue("@h",     entrada.IdHistoria);
                cmd.Parameters.AddWithValue("@prof",  entrada.Profesional.IdProfesional);
                cmd.Parameters.AddWithValue("@turno", (object?)idTurno ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@sin",   (object?)entrada.Sintomas      ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@diag",  (object?)entrada.Diagnostico   ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@trat",  (object?)entrada.Tratamiento   ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@obs",   (object?)entrada.Observaciones ?? DBNull.Value);
                idEntrada = Convert.ToInt32(cmd.ExecuteScalar());
            }

            if (idTurno is int it)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE turno SET estado = 'ATENDIDO' WHERE id_turno = @t", conn, tx);
                cmd.Parameters.AddWithValue("@t", it);
                cmd.ExecuteNonQuery();
            }

            if (idCola is int ic)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE cola_espera SET estado = 'FINALIZADO' WHERE id_cola = @c", conn, tx);
                cmd.Parameters.AddWithValue("@c", ic);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return idEntrada;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
