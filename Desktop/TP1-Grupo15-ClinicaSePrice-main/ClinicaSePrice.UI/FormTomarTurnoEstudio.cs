using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormTomarTurnoEstudio : Form
{
    private readonly TipoEstudioService _tipoEstudioService = new();
    private readonly PacienteService    _pacienteService    = new();
    private readonly TurnoService       _turnoService       = new();

    private List<SlotDisponible> _slots = new();
    private Paciente?            _pacienteSel;

    public FormTomarTurnoEstudio()
    {
        InitializeComponent();
    }

    private void FormTomarTurnoEstudio_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Administrativo, Roles.Recepcionista, Roles.Paciente)) return;
        try
        {
            cmbTipoEstudio.DataSource    = _tipoEstudioService.ListarTodos();
            cmbTipoEstudio.DisplayMember = nameof(TipoEstudio.Nombre);
            cmbTipoEstudio.ValueMember   = nameof(TipoEstudio.IdTipoEstudio);
            cmbTipoEstudio.SelectedIndex = -1;

            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today.AddDays(14);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private TipoEstudio? TipoSel => cmbTipoEstudio.SelectedItem as TipoEstudio;

    private void cmbTipoEstudio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (TipoSel is not { } t)
        {
            lblPreparacion.Text = "";
            return;
        }
        var prep = t.RequiereAyuno
            ? $"⚠ Requiere ayuno. {t.PreparacionPrevia ?? ""}".Trim()
            : (string.IsNullOrWhiteSpace(t.PreparacionPrevia) ? "Sin preparación previa." : t.PreparacionPrevia!);
        lblPreparacion.Text = $"Sector: {t.Sector}   |   Duración: {t.DuracionMin} min   |   {prep}";
    }

    private void btnVerDisponibilidad_Click(object? sender, EventArgs e)
    {
        if (TipoSel is not { } tipo)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Disponibilidad",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            _slots = _turnoService.GenerarSlotsEstudio(tipo, dtpDesde.Value, dtpHasta.Value);
            grid.DataSource = _slots.Select(s => new
            {
                s.FechaHora,
                Día   = s.DiaNombre,
                Fecha = s.Fecha,
                Hora  = s.Hora
            }).ToList();

            if (grid.Columns["FechaHora"] is { } col)
                col.Visible = false;

            lblSlots.Text = _slots.Count == 0
                ? "Sin turnos disponibles en el rango."
                : $"{_slots.Count} turno(s) disponible(s)";
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al generar disponibilidad:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnBuscarPaciente_Click(object? sender, EventArgs e)
    {
        var dni = txtDni.Text.Trim();
        if (dni.Length == 0)
        {
            MessageBox.Show("Ingresá un DNI.", "Buscar paciente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _pacienteSel = _pacienteService.BuscarPorDni(dni);
            if (_pacienteSel is null)
            {
                lblPaciente.Text = "No encontrado.";
                var res = MessageBox.Show(
                    $"No existe un paciente con DNI {dni}. ¿Querés registrarlo?",
                    "Paciente no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                    RegistrarPaciente();
            }
            else
            {
                var cob = _pacienteSel.TieneCobertura
                    ? $" - {_pacienteSel.ObraSocial!.Nombre}"
                    : " - Particular";
                lblPaciente.Text = $"{_pacienteSel.NombreCompleto}{cob}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al buscar paciente:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnRegistrarPaciente_Click(object? sender, EventArgs e) => RegistrarPaciente();

    private void RegistrarPaciente()
    {
        using var f = new FormPacienteEdit();
        if (f.ShowDialog(this) == DialogResult.OK && txtDni.Text.Trim().Length > 0)
            btnBuscarPaciente_Click(this, EventArgs.Empty);
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        if (TipoSel is not { } tipo)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Confirmar turno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (grid.CurrentRow is null)
        {
            MessageBox.Show("Seleccioná un horario de la grilla.", "Confirmar turno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_pacienteSel is null)
        {
            MessageBox.Show("Buscá y seleccioná un paciente.", "Confirmar turno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fechaHora = (DateTime)grid.CurrentRow.Cells["FechaHora"].Value;
        var prep = tipo.RequiereAyuno
            ? $"\n\nIMPORTANTE: requiere ayuno. {tipo.PreparacionPrevia ?? ""}".TrimEnd()
            : "";

        var confirm = MessageBox.Show(
            $"¿Confirmar turno de estudio?\n\n" +
            $"Paciente: {_pacienteSel.NombreCompleto}\n" +
            $"Estudio: {tipo.Nombre} ({tipo.Sector})\n" +
            $"Fecha y hora: {fechaHora:dddd dd/MM/yyyy HH:mm}" + prep,
            "Confirmar turno", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _turnoService.TomarTurnoEstudio(_pacienteSel, tipo, fechaHora);
            MessageBox.Show("Turno de estudio registrado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnVerDisponibilidad_Click(this, EventArgs.Empty);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "No permitido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar el turno:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
