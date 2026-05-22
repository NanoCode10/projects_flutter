using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.UI;

public partial class FormPacientes : Form
{
    private readonly PacienteService _service = new();
    private List<Paciente> _ultimaCarga = new();

    public FormPacientes()
    {
        InitializeComponent();
    }

    private void FormPacientes_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Administrativo, Roles.Recepcionista)) return;
        Recargar();
    }

    private void Recargar()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var texto = txtBuscar.Text.Trim();
            _ultimaCarga = _service.Buscar(texto);
            grid.DataSource = _ultimaCarga.Select(p => new
            {
                p.IdPaciente,
                p.Dni,
                p.Apellido,
                p.Nombre,
                FechaNac    = p.FechaNacimiento?.ToString("dd/MM/yyyy") ?? "",
                Telefono    = p.Telefono ?? "",
                ObraSocial  = p.ObraSocial?.Nombre ?? "-",
                Afiliado    = p.NumeroAfiliado ?? ""
            }).ToList();

            if (grid.Columns["IdPaciente"] is { } col)
                col.Visible = false;

            lblTotal.Text = $"{_ultimaCarga.Count} paciente(s)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar pacientes:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private Paciente? PacienteSeleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdPaciente"].Value;
        return _ultimaCarga.FirstOrDefault(p => p.IdPaciente == id);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Recargar();

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Clear();
        Recargar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var f = new FormPacienteEdit();
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var p = PacienteSeleccionado();
        if (p is null)
        {
            MessageBox.Show("Seleccioná un paciente.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormPacienteEdit(p);
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        var p = PacienteSeleccionado();
        if (p is null)
        {
            MessageBox.Show("Seleccioná un paciente.", "Eliminar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"¿Eliminar al paciente {p.NombreCompleto} (DNI {p.Dni})?\n\n" +
            "Si tiene turnos o entradas en historia clínica, la operación será rechazada.",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        try
        {
            _service.Eliminar(p.IdPaciente);
            Recargar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show(
                "No se puede eliminar: el paciente tiene turnos, órdenes o historia clínica asociada.",
                "No permitido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al eliminar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void grid_DoubleClick(object? sender, EventArgs e) => btnModificar_Click(sender, e);

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void txtBuscar_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            Recargar();
            e.SuppressKeyPress = true;
        }
    }
}
