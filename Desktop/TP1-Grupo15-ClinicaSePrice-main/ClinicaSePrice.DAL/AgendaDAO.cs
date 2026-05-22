using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class AgendaDAO
{
    private const string SqlSelectBase = @"
        SELECT id_agenda, id_profesional, dia_semana,
               hora_inicio, hora_fin, duracion_turno_min, consultorio
        FROM   agenda";

    public Agenda? BuscarPorId(int idAgenda)
    {
        const string sql = SqlSelectBase + " WHERE id_agenda = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idAgenda);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public List<Agenda> ListarPorProfesional(int idProfesional)
    {
        const string sql = SqlSelectBase + @"
            WHERE id_profesional = @id
            ORDER BY dia_semana, hora_inicio";

        var lista = new List<Agenda>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idProfesional);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    public int Registrar(Agenda agenda)
    {
        const string sql = @"
            INSERT INTO agenda
                (id_profesional, dia_semana, hora_inicio, hora_fin, duracion_turno_min, consultorio)
            VALUES
                (@id_prof, @dia, @ini, @fin, @dur, @consultorio);
            SELECT LAST_INSERT_ID();";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        AgregarParametros(cmd, agenda);
        agenda.IdAgenda = Convert.ToInt32(cmd.ExecuteScalar());
        return agenda.IdAgenda;
    }

    public void Actualizar(Agenda agenda)
    {
        const string sql = @"
            UPDATE agenda
               SET dia_semana = @dia,
                   hora_inicio = @ini,
                   hora_fin = @fin,
                   duracion_turno_min = @dur,
                   consultorio = @consultorio
             WHERE id_agenda = @id_agenda";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        AgregarParametros(cmd, agenda);
        cmd.Parameters.AddWithValue("@id_agenda", agenda.IdAgenda);
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int idAgenda)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand("DELETE FROM agenda WHERE id_agenda = @id", conn);
        cmd.Parameters.AddWithValue("@id", idAgenda);
        cmd.ExecuteNonQuery();
    }

    private static void AgregarParametros(MySqlCommand cmd, Agenda a)
    {
        cmd.Parameters.AddWithValue("@id_prof",     a.IdProfesional);
        cmd.Parameters.AddWithValue("@dia",         (int)a.DiaSemana);
        cmd.Parameters.AddWithValue("@ini",         a.HoraInicio);
        cmd.Parameters.AddWithValue("@fin",         a.HoraFin);
        cmd.Parameters.AddWithValue("@dur",         a.DuracionTurnoMin);
        cmd.Parameters.AddWithValue("@consultorio", (object?)a.Consultorio ?? DBNull.Value);
    }

    private static Agenda Mapear(MySqlDataReader r) => new()
    {
        IdAgenda         = r.GetInt32("id_agenda"),
        IdProfesional    = r.GetInt32("id_profesional"),
        DiaSemana        = (DiaSemana)r.GetInt32("dia_semana"),
        HoraInicio       = r.GetTimeSpan("hora_inicio"),
        HoraFin          = r.GetTimeSpan("hora_fin"),
        DuracionTurnoMin = r.GetInt32("duracion_turno_min"),
        Consultorio      = r.IsDBNull(r.GetOrdinal("consultorio")) ? null : r.GetString("consultorio")
    };
}
