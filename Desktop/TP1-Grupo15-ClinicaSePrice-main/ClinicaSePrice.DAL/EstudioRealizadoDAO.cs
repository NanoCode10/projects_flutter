using ClinicaSePrice.Entidades;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.DAL;

public class EstudioRealizadoDAO
{
    // CU-B-003: registra el estudio realizado, descuenta los insumos
    // consumidos del stock, y cierra el circuito (cola FINALIZADO; turno
    // ATENDIDO si vino de turno; orden REALIZADO si vino de orden).
    // Todo en una transacción. Devuelve el id del estudio realizado.
    public int RegistrarYCerrar(EstudioRealizado estudio,
        IReadOnlyDictionary<int, int> insumosUsados,
        int idCola, int? idTurno, int? idOrden)
    {
        using var conn = ConexionDB.NuevaConexion();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            int idEstudio;
            using (var cmd = new MySqlCommand(@"
                INSERT INTO estudio_realizado
                    (id_paciente, id_tipo_estudio, id_turno, id_orden,
                     id_profesional, observaciones, comprobante_codigo)
                VALUES
                    (@id_pac, @id_te, @id_turno, @id_orden,
                     @id_prof, @obs, @comprobante);
                SELECT LAST_INSERT_ID();", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id_pac",      estudio.Paciente.IdPaciente);
                cmd.Parameters.AddWithValue("@id_te",       estudio.TipoEstudio.IdTipoEstudio);
                cmd.Parameters.AddWithValue("@id_turno",    (object?)idTurno ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id_orden",    (object?)idOrden ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id_prof",     estudio.Profesional.IdProfesional);
                cmd.Parameters.AddWithValue("@obs",         (object?)estudio.Observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@comprobante", estudio.ComprobanteCodigo);
                idEstudio = Convert.ToInt32(cmd.ExecuteScalar());
            }

            foreach (var (idInsumo, cantidad) in insumosUsados)
            {
                if (cantidad <= 0) continue;

                int stock;
                using (var cmd = new MySqlCommand(
                    "SELECT stock_actual FROM insumo WHERE id_insumo = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", idInsumo);
                    var res = cmd.ExecuteScalar();
                    if (res is null)
                        throw new InvalidOperationException($"El insumo {idInsumo} no existe.");
                    stock = Convert.ToInt32(res);
                }

                if (stock < cantidad)
                    throw new InvalidOperationException(
                        $"Stock insuficiente del insumo (disponible {stock}, requerido {cantidad}).");

                using (var cmd = new MySqlCommand(
                    "UPDATE insumo SET stock_actual = stock_actual - @c WHERE id_insumo = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@c", cantidad);
                    cmd.Parameters.AddWithValue("@id", idInsumo);
                    cmd.ExecuteNonQuery();
                }
            }

            using (var cmd = new MySqlCommand(
                "UPDATE cola_espera SET estado = 'FINALIZADO' WHERE id_cola = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", idCola);
                cmd.ExecuteNonQuery();
            }

            if (idTurno is int it)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE turno SET estado = 'ATENDIDO' WHERE id_turno = @t", conn, tx);
                cmd.Parameters.AddWithValue("@t", it);
                cmd.ExecuteNonQuery();
            }

            if (idOrden is int io)
            {
                using var cmd = new MySqlCommand(
                    "UPDATE orden_servicio SET estado = 'REALIZADO' WHERE id_orden = @o", conn, tx);
                cmd.Parameters.AddWithValue("@o", io);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            estudio.IdEstudioRealizado = idEstudio;
            return idEstudio;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
