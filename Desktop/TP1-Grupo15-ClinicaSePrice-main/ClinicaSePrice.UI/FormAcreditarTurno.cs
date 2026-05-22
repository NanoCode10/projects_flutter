using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormAcreditarTurno : Form
{
    private readonly PacienteService _pacienteService = new();
    private readonly TurnoService    _turnoService    = new();

    private Paciente?     _paciente;
    private List<Turno>   _turnos = new();
    private readonly TipoTurno _tipo;

    public FormAcreditarTurno() : this(TipoTurno.CONSULTORIO) { }

    public FormAcreditarTurno(TipoTurno tipo)
    {
        InitializeComponent();
        _tipo = tipo;
        Text = tipo == TipoTurno.ESTUDIO
            ? "Acreditar turno de estudio (CU-B-002C)"
            : "Acreditar turno (CU-A-002)";
        Load += (_, _) => AccesoForm.Verificar(this, Roles.Recepcionista);
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        var dni = txtDni.Text.Trim();
        if (dni.Length == 0)
        {
            MessageBox.Show("Ingresá un DNI.", "Buscar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            _paciente = _pacienteService.BuscarPorDni(dni);
            if (_paciente is null)
            {
                lblPaciente.Text = "Paciente no encontrado.";
                LimpiarTurnos();
                return;
            }

            var cobertura = _paciente.TieneCobertura
                ? $"Obra social: {_paciente.ObraSocial!.Nombre}"
                : "Sin obra social (Particular)";
            lblPaciente.Text = $"{_paciente.NombreCompleto}  —  {cobertura}";

            ConfigurarModalidad();
            CargarTurnos();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al buscar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ConfigurarModalidad()
    {
        if (_paciente!.TieneCobertura)
        {
            rbObraSocial.Enabled = true;
            rbObraSocial.Checked = true;
        }
        else
        {
            rbObraSocial.Enabled = false;
            rbParticular.Checked = true;
        }
    }

    private void CargarTurnos()
    {
        _turnos = _tipo == TipoTurno.ESTUDIO
            ? _turnoService.ListarTurnosEstudioParaAcreditar(_paciente!.IdPaciente)
            : _turnoService.ListarTurnosParaAcreditar(_paciente!.IdPaciente);

        grid.DataSource = _turnos.Select(t => new
        {
            t.IdTurno,
            Hora        = t.FechaHora.ToString("HH:mm"),
            Detalle     = _tipo == TipoTurno.ESTUDIO
                            ? t.TipoEstudio?.Nombre ?? "-"
                            : t.Profesional?.NombreCompleto ?? "-",
            Sector      = _tipo == TipoTurno.ESTUDIO
                            ? t.Sector ?? "-"
                            : t.Profesional?.Especialidad.Nombre ?? "-",
            Consultorio = t.Consultorio ?? "-"
        }).ToList();

        if (grid.Columns["IdTurno"] is { } col)
            col.Visible = false;

        var sustantivo = _tipo == TipoTurno.ESTUDIO ? "estudio" : "consultorio";
        lblTurnos.Text = _turnos.Count == 0
            ? $"El paciente no tiene turnos de {sustantivo} pendientes para hoy."
            : $"{_turnos.Count} turno(s) pendiente(s) hoy";
    }

    private void LimpiarTurnos()
    {
        _turnos = new();
        grid.DataSource = null;
        lblTurnos.Text = "";
    }

    private void btnAcreditar_Click(object? sender, EventArgs e)
    {
        if (_paciente is null)
        {
            MessageBox.Show("Buscá primero un paciente.", "Acreditar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (grid.CurrentRow is null)
        {
            MessageBox.Show("Seleccioná un turno de la grilla.", "Acreditar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var idTurno = (int)grid.CurrentRow.Cells["IdTurno"].Value;
        var modalidad = rbObraSocial.Checked
            ? ModalidadPago.OBRA_SOCIAL
            : ModalidadPago.PARTICULAR;

        var turno = _turnos.First(t => t.IdTurno == idTurno);
        var detalle = _tipo == TipoTurno.ESTUDIO
            ? turno.TipoEstudio?.Nombre ?? "estudio"
            : turno.Profesional?.NombreCompleto ?? "-";
        var confirm = MessageBox.Show(
            $"¿Acreditar el turno?\n\n" +
            $"Paciente: {_paciente.NombreCompleto}\n" +
            $"Turno: {turno.FechaHora:HH:mm} - {detalle}\n" +
            $"Modalidad: {modalidad}",
            "Confirmar acreditación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var numeroOrden = _tipo == TipoTurno.ESTUDIO
                ? _turnoService.AcreditarTurnoEstudio(idTurno, modalidad)
                : _turnoService.AcreditarTurno(idTurno, modalidad);
            MessageBox.Show(
                $"Paciente acreditado.\n\nNúmero de orden en la cola: {numeroOrden}",
                "Acreditación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarTurnos(); // el turno acreditado ya no debe aparecer
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "No permitido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al acreditar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void txtDni_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            btnBuscar_Click(sender, e);
            e.SuppressKeyPress = true;
        }
    }
}
