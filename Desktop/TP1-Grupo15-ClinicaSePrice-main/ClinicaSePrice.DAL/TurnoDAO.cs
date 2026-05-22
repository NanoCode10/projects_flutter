using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class TurnoDAO
{
    private const string SqlSelectBase = @"
        SELECT t.id_turno, t.tipo, t.fecha_hora, t.consultorio, t.sector,
               t.estado, t.modalidad_pago, t.fecha_creacion,
               pa.id_paciente, perp.dni AS pac_dni, perp.nombre AS pac_nombre, perp.apellido AS pac_apellido,
               pr.id_profesional, perpr.nombre AS prof_nombre, perpr.apellido AS prof_apellido,
               e.id_especialidad, e.nombre AS especialidad_nombre,
               te.id_tipo_estudio, te.nombre AS tipo_estudio_nombre, te.sector AS tipo_estudio_sector
        FROM   turno t
        JOIN   paciente pa     ON pa.id_paciente = t.id_paciente
        JOIN   persona  perp   ON perp.id_persona = pa.id_persona
        LEFT JOIN profesional pr   ON pr.id_profesional = t.id_profesional
        LEFT JOIN persona perpr    ON perpr.id_persona = pr.id_persona
        LEFT JOIN especialidad e   ON e.id_especialidad = pr.id_especialidad
        LEFT JOIN tipo_estudio te  ON te.id_tipo_estudio = t.id_tipo_estudio";

    // Fechas/hora de turnos NO cancelados de un profesional en un rango.
    // Sirve para descontar slots ya ocupados al generar disponibilidad.
    public HashSet<DateTime> ListarHorariosOcupados(int idProfesional, DateTime desde, DateTime hasta)
    {
        const string sql = @"
            SELECT fecha_hora
            FROM   turno
            WHERE  id_profesional = @id_prof
              AND  estado <> 'CANCELADO'
              AND  fecha_hora >= @desde
              AND  fecha_hora <  @hasta";

        var ocupados = new HashSet<DateTime>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_prof", idProfesional);
        cmd.Parameters.AddWithValue("@desde", desde);
        cmd.Parameters.AddWithValue("@hasta", hasta);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            ocupados.Add(reader.GetDateTime("fecha_hora"));
        return ocupados;
    }

    // ¿El paciente ya tiene un turno activo (no cancelado) exactamente a esa fecha/hora?
    public bool PacienteTieneTurnoEn(int idPaciente, DateTime fechaHora)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM   turno
            WHERE  id_paciente = @id_pac
              AND  estado <> 'CANCELADO'
              AND  fecha_hora = @fh";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_pac", idPaciente);
        cmd.Parameters.AddWithValue("@fh", fechaHora);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // Horarios ocupados de un tipo de estudio (turnos ESTUDIO no cancelados).
    public HashSet<DateTime> ListarHorariosOcupadosEstudio(int idTipoEstudio, DateTime desde, DateTime hasta)
    {
        const string sql = @"
            SELECT fecha_hora
            FROM   turno
            WHERE  id_tipo_estudio = @id_te
              AND  tipo = 'ESTUDIO'
              AND  estado <> 'CANCELADO'
              AND  fecha_hora >= @desde
              AND  fecha_hora <  @hasta";

        var ocupados = new HashSet<DateTime>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_te", idTipoEstudio);
        cmd.Parameters.AddWithValue("@desde", desde);
        cmd.Parameters.AddWithValue("@hasta", hasta);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            ocupados.Add(reader.GetDateTime("fecha_hora"));
        return ocupados;
    }

    public bool TipoEstudioTieneTurnoEn(int idTipoEstudio, DateTime fechaHora)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM   turno
            WHERE  id_tipo_estudio = @id_te
              AND  tipo = 'ESTUDIO'
              AND  estado <> 'CANCELADO'
              AND  fecha_hora = @fh";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_te", idTipoEstudio);
        cmd.Parameters.AddWithValue("@fh", fechaHora);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public bool ProfesionalTieneTurnoEn(int idProfesional, DateTime fechaHora)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM   turno
            WHERE  id_profesional = @id_prof
              AND  estado <> 'CANCELADO'
              AND  fecha_hora = @fh";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_prof", idProfesional);
        cmd.Parameters.AddWithValue("@fh", fechaHora);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public int Registrar(Turno turno)
    {
        const string sql = @"
            INSERT INTO turno
                (tipo, id_paciente, id_profesional, id_tipo_estudio,
                 fecha_hora, consultorio, sector, estado, modalidad_pago)
            VALUES
                (@tipo, @id_pac, @id_prof, @id_te,
                 @fh, @consultorio, @sector, @estado, @modalidad);
            SELECT LAST_INSERT_ID();";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@tipo",        turno.Tipo.ToString());
        cmd.Parameters.AddWithValue("@id_pac",      turno.Paciente.IdPaciente);
        cmd.Parameters.AddWithValue("@id_prof",     (object?)turno.Profesional?.IdProfesional ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id_te",       (object?)turno.TipoEstudio?.IdTipoEstudio ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@fh",          turno.FechaHora);
        cmd.Parameters.AddWithValue("@consultorio", (object?)turno.Consultorio ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@sector",      (object?)turno.Sector ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@estado",      turno.Estado.ToString());
        cmd.Parameters.AddWithValue("@modalidad",   turno.ModalidadPago is null ? DBNull.Value : turno.ModalidadPago.ToString());
        turno.IdTurno = Convert.ToInt32(cmd.ExecuteScalar());
        return turno.IdTurno;
    }

    public Turno? BuscarPorId(int idTurno)
    {
        const string sql = SqlSelectBase + " WHERE t.id_turno = @id";

        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idTurno);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    // Turnos de consultorio PENDIENTES del paciente para el día de hoy.
    public List<Turno> ListarPendientesConsultorioHoy(int idPaciente)
    {
        const string sql = SqlSelectBase + @"
            WHERE t.id_paciente = @id_pac
              AND t.tipo = 'CONSULTORIO'
              AND t.estado = 'PENDIENTE'
              AND DATE(t.fecha_hora) = CURDATE()
            ORDER BY t.fecha_hora";

        var lista = new List<Turno>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_pac", idPaciente);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    // Turnos de estudio PENDIENTES del paciente para el día de hoy.
    public List<Turno> ListarPendientesEstudioHoy(int idPaciente)
    {
        const string sql = SqlSelectBase + @"
            WHERE t.id_paciente = @id_pac
              AND t.tipo = 'ESTUDIO'
              AND t.estado = 'PENDIENTE'
              AND DATE(t.fecha_hora) = CURDATE()
            ORDER BY t.fecha_hora";

        var lista = new List<Turno>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_pac", idPaciente);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    // Acredita el turno (PENDIENTE -> PRESENTE + modalidad) y lo encola en
    // cola_espera con un número de orden por sector/día. Operación atómica.
    // Devuelve el número de orden asignado.
    public int AcreditarTurnoYEncolar(int idTurno, ModalidadPago modalidad, string sector)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idPaciente;
            using (var cmd = new MySqlCommand(
                "SELECT id_paciente FROM turno WHERE id_turno = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idTurno);
                var res = cmd.ExecuteScalar();
                if (res is null)
                    throw new InvalidOperationException("El turno no existe.");
                idPaciente = Convert.ToInt32(res);
            }

            using (var cmd = new MySqlCommand(@"
                UPDATE turno
                   SET estado = 'PRESENTE', modalidad_pago = @mod
                 WHERE id_turno = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@mod", modalidad.ToString());
                cmd.Parameters.AddWithValue("@id", idTurno);
                cmd.ExecuteNonQuery();
            }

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
                    (@id_pac, @id_turno, @sector, @num, 'EN_ESPERA')", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac", idPaciente);
                cmd.Parameters.AddWithValue("@id_turno", idTurno);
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

    public List<Turno> ListarPorPaciente(int idPaciente)
    {
        const string sql = SqlSelectBase + @"
            WHERE t.id_paciente = @id_pac
            ORDER BY t.fecha_hora DESC";

        var lista = new List<Turno>();
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id_pac", idPaciente);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            lista.Add(Mapear(reader));
        return lista;
    }

    private static Turno Mapear(MySqlDataReader r)
    {
        var turno = new Turno
        {
            IdTurno       = r.GetInt32("id_turno"),
            Tipo          = Enum.Parse<TipoTurno>(r.GetString("tipo")),
            FechaHora     = r.GetDateTime("fecha_hora"),
            Consultorio   = r.IsDBNull(r.GetOrdinal("consultorio")) ? null : r.GetString("consultorio"),
            Sector        = r.IsDBNull(r.GetOrdinal("sector"))      ? null : r.GetString("sector"),
            Estado        = Enum.Parse<EstadoTurno>(r.GetString("estado")),
            ModalidadPago = r.IsDBNull(r.GetOrdinal("modalidad_pago"))
                            ? null : Enum.Parse<ModalidadPago>(r.GetString("modalidad_pago")),
            FechaCreacion = r.GetDateTime("fecha_creacion"),
            Paciente = new Paciente
            {
                IdPaciente = r.GetInt32("id_paciente"),
                Dni        = r.GetString("pac_dni"),
                Nombre     = r.GetString("pac_nombre"),
                Apellido   = r.GetString("pac_apellido")
            }
        };

        if (!r.IsDBNull(r.GetOrdinal("id_profesional")))
        {
            turno.Profesional = new Profesional
            {
                IdProfesional = r.GetInt32("id_profesional"),
                Nombre        = r.GetString("prof_nombre"),
                Apellido      = r.GetString("prof_apellido"),
                Especialidad  = new Especialidad
                {
                    IdEspecialidad = r.GetInt32("id_especialidad"),
                    Nombre         = r.GetString("especialidad_nombre")
                }
            };
        }

        if (!r.IsDBNull(r.GetOrdinal("id_tipo_estudio")))
        {
            turno.TipoEstudio = new TipoEstudio
            {
                IdTipoEstudio = r.GetInt32("id_tipo_estudio"),
                Nombre        = r.GetString("tipo_estudio_nombre"),
                Sector        = r.GetString("tipo_estudio_sector")
            };
        }

        return turno;
    }
}
