using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormAgenda : Form
{
    private readonly ProfesionalService _profesionalService = new();
    private readonly AgendaService      _agendaService = new();
    private List<Agenda> _bloques = new();

    public FormAgenda()
    {
        InitializeComponent();
    }

    private void FormAgenda_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Administrativo)) return;
        try
        {
            var profesionales = _profesionalService.ListarTodos();
            cmbProfesional.DataSource    = profesionales;
            cmbProfesional.DisplayMember = nameof(Profesional.NombreCompleto);
            cmbProfesional.ValueMember   = nameof(Profesional.IdProfesional);
            cmbProfesional.SelectedIndex = profesionales.Count > 0 ? 0 : -1;
            RecargarBloques();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar profesionales:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int? ProfesionalSeleccionadoId =>
        cmbProfesional.SelectedValue is int id ? id : null;

    private void RecargarBloques()
    {
        if (ProfesionalSeleccionadoId is not int idProf)
        {
            grid.DataSource = null;
            lblTotal.Text = "";
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            _bloques = _agendaService.ListarPorProfesional(idProf);
            grid.DataSource = _bloques.Select(b => new
            {
                b.IdAgenda,
                Día          = b.DiaNombre,
                Desde        = b.HoraInicio.ToString(@"hh\:mm"),
                Hasta        = b.HoraFin.ToString(@"hh\:mm"),
                DuracionMin  = b.DuracionTurnoMin,
                Consultorio  = b.Consultorio ?? "-"
            }).ToList();

            if (grid.Columns["IdAgenda"] is { } col)
                col.Visible = false;

            lblTotal.Text = $"{_bloques.Count} bloque(s)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar la agenda:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private Agenda? Seleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdAgenda"].Value;
        return _bloques.FirstOrDefault(b => b.IdAgenda == id);
    }

    private void cmbProfesional_SelectedIndexChanged(object? sender, EventArgs e) => RecargarBloques();

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        if (ProfesionalSeleccionadoId is not int idProf)
        {
            MessageBox.Show("Seleccioná un profesional.", "Nuevo bloque",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormAgendaEdit(idProf);
        if (f.ShowDialog(this) == DialogResult.OK)
            RecargarBloques();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var b = Seleccionado();
        if (b is null)
        {
            MessageBox.Show("Seleccioná un bloque.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormAgendaEdit(b.IdProfesional, b);
        if (f.ShowDialog(this) == DialogResult.OK)
            RecargarBloques();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        var b = Seleccionado();
        if (b is null)
        {
            MessageBox.Show("Seleccioná un bloque.", "Eliminar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"¿Eliminar el bloque {b.DiaNombre} {b.Rango}?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        try
        {
            _agendaService.Eliminar(b.IdAgenda);
            RecargarBloques();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al eliminar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void grid_DoubleClick(object? sender, EventArgs e) => btnModificar_Click(sender, e);

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
