using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormProfesionales : Form
{
    private readonly ProfesionalService _service = new();
    private List<Profesional> _ultimaCarga = new();

    public FormProfesionales()
    {
        InitializeComponent();
    }

    private void FormProfesionales_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Administrativo)) return;
        Recargar();
    }

    private void Recargar()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _ultimaCarga = _service.Buscar(txtBuscar.Text.Trim());
            grid.DataSource = _ultimaCarga.Select(p => new
            {
                p.IdProfesional,
                p.Dni,
                p.Apellido,
                p.Nombre,
                Especialidad = p.Especialidad.Nombre,
                p.Matricula,
                Telefono = p.Telefono ?? "",
                Estado   = p.Activo ? "Activo" : "Inactivo"
            }).ToList();

            if (grid.Columns["IdProfesional"] is { } col)
                col.Visible = false;

            lblTotal.Text = $"{_ultimaCarga.Count} profesional(es)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar profesionales:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private Profesional? Seleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdProfesional"].Value;
        return _ultimaCarga.FirstOrDefault(p => p.IdProfesional == id);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Recargar();

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Clear();
        Recargar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var f = new FormProfesionalEdit();
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var p = Seleccionado();
        if (p is null)
        {
            MessageBox.Show("Seleccioná un profesional.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormProfesionalEdit(p);
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnToggleEstado_Click(object? sender, EventArgs e)
    {
        var p = Seleccionado();
        if (p is null)
        {
            MessageBox.Show("Seleccioná un profesional.", "Activar / Desactivar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var accion = p.Activo ? "desactivar" : "activar";
        var res = MessageBox.Show(
            $"¿Querés {accion} a {p.NombreCompleto} (matrícula {p.Matricula})?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res != DialogResult.Yes) return;

        try
        {
            _service.CambiarEstado(p.IdProfesional, !p.Activo);
            Recargar();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cambiar el estado:\n\n{ex.Message}",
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
