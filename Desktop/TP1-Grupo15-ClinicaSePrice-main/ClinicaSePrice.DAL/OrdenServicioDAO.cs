using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class OrdenServicioDAO
{
    public int? ObtenerIdTipoEstudio(int idOrden)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var cmd = new MySqlCommand(
            "SELECT id_tipo_estudio FROM orden_servicio WHERE id_orden = @id", conn);
        cmd.Parameters.AddWithValue("@id", idOrden);
        var res = cmd.ExecuteScalar();
        return res is null or DBNull ? null : Convert.ToInt32(res);
    }

    // CU-B-002B: crea la orden de servicio y la encola en el sector del
    // estudio, todo en una transacción. Devuelve (idOrden, numeroOrden).
    public (int IdOrden, int NumeroOrden) RegistrarYEncolar(OrdenServicio orden, string sector)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idOrden;
            using (var cmd = new MySqlCommand(@"
                INSERT INTO orden_servicio
                    (id_paciente, id_tipo_estudio, id_profesional_solicitante,
                     sector_origen, ubicacion, preparacion, estado)
                VALUES
                    (@id_pac, @id_te, @id_prof, @sector_origen,
                     @ubicacion, @preparacion, 'PENDIENTE');
                SELECT LAST_INSERT_ID();", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac",        orden.Paciente.IdPaciente);
                cmd.Parameters.AddWithValue("@id_te",         orden.TipoEstudio.IdTipoEstudio);
                cmd.Parameters.AddWithValue("@id_prof",       orden.ProfesionalSolicitante.IdProfesional);
                cmd.Parameters.AddWithValue("@sector_origen", orden.SectorOrigen.ToString());
                cmd.Parameters.AddWithValue("@ubicacion",     (object?)orden.Ubicacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@preparacion",   (object?)orden.Preparacion ?? DBNull.Value);
                idOrden = Convert.ToInt32(cmd.ExecuteScalar());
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
                    (id_paciente, id_turno, id_orden, sector, numero_orden, estado)
                VALUES
                    (@id_pac, NULL, @id_orden, @sector, @num, 'EN_ESPERA')", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac",   orden.Paciente.IdPaciente);
                cmd.Parameters.AddWithValue("@id_orden", idOrden);
                cmd.Parameters.AddWithValue("@sector",   sector);
                cmd.Parameters.AddWithValue("@num",      numeroOrden);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            orden.IdOrden = idOrden;
            return (idOrden, numeroOrden);
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
