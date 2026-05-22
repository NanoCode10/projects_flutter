using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormTomarTurno : Form
{
    private readonly EspecialidadService _especialidadService = new();
    private readonly ProfesionalService  _profesionalService  = new();
    private readonly PacienteService     _pacienteService     = new();
    private readonly TurnoService        _turnoService        = new();

    private List<SlotDisponible> _slots = new();
    private Paciente?            _pacienteSel;

    public FormTomarTurno()
    {
        InitializeComponent();
    }

    private void FormTomarTurno_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Administrativo, Roles.Recepcionista, Roles.Paciente)) return;
        try
        {
            cmbEspecialidad.DataSource    = _especialidadService.ListarTodas();
            cmbEspecialidad.DisplayMember = nameof(Especialidad.Nombre);
            cmbEspecialidad.ValueMember   = nameof(Especialidad.IdEspecialidad);
            cmbEspecialidad.SelectedIndex = -1;

            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today.AddDays(14);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void cmbEspecialidad_SelectedIndexChanged(object? sender, EventArgs e)
    {
        cmbProfesional.DataSource = null;
        if (cmbEspecialidad.SelectedValue is not int idEsp) return;

        try
        {
            var profs = _profesionalService.ListarActivosPorEspecialidad(idEsp);
            cmbProfesional.DataSource    = profs;
            cmbProfesional.DisplayMember = nameof(Profesional.NombreCompleto);
            cmbProfesional.ValueMember   = nameof(Profesional.IdProfesional);
            cmbProfesional.SelectedIndex = profs.Count > 0 ? 0 : -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar profesionales:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Profesional? ProfesionalSel => cmbProfesional.SelectedItem as Profesional;

    private void btnVerDisponibilidad_Click(object? sender, EventArgs e)
    {
        if (ProfesionalSel is not { } prof)
        {
            MessageBox.Show("Seleccioná una especialidad y un profesional.", "Disponibilidad",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            _slots = _turnoService.GenerarSlotsDisponibles(
                prof.IdProfesional, dtpDesde.Value, dtpHasta.Value);

            grid.DataSource = _slots.Select(s => new
            {
                s.FechaHora,
                Día         = s.DiaNombre,
                Fecha       = s.Fecha,
                Hora        = s.Hora,
                Consultorio = s.Consultorio ?? "-"
            }).ToList();

            if (grid.Columns["FechaHora"] is { } col)
                col.Visible = false;

            lblSlots.Text = _slots.Count == 0
                ? "Sin turnos disponibles en el rango (¿el profesional tiene agenda cargada?)"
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
        if (ProfesionalSel is not { } prof)
        {
            MessageBox.Show("Seleccioná un profesional.", "Confirmar turno",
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
        var slot = _slots.FirstOrDefault(s => s.FechaHora == fechaHora);
        if (slot is null) return;

        var confirm = MessageBox.Show(
            $"¿Confirmar turno?\n\n" +
            $"Paciente: {_pacienteSel.NombreCompleto}\n" +
            $"Profesional: {prof.NombreCompleto} ({prof.Especialidad.Nombre})\n" +
            $"Fecha y hora: {fechaHora:dddd dd/MM/yyyy HH:mm}\n" +
            $"Consultorio: {slot.Consultorio ?? "-"}",
            "Confirmar turno", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _turnoService.TomarTurnoConsultorio(_pacienteSel, prof, fechaHora, slot.Consultorio);
            MessageBox.Show("Turno registrado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnVerDisponibilidad_Click(this, EventArgs.Empty); // refrescar grilla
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
