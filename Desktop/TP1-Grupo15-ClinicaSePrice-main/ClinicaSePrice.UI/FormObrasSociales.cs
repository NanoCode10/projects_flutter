using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormObrasSociales : Form
{
    private readonly ObraSocialService _service = new();
    private List<ObraSocial> _ultimaCarga = new();

    public FormObrasSociales()
    {
        InitializeComponent();
    }

    private void FormObrasSociales_Load(object? sender, EventArgs e)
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
            grid.DataSource = _ultimaCarga.Select(o => new
            {
                o.IdObraSocial,
                o.Nombre,
                Estado = o.Activo ? "Activa" : "Inactiva"
            }).ToList();

            if (grid.Columns["IdObraSocial"] is { } col)
                col.Visible = false;

            lblTotal.Text = $"{_ultimaCarga.Count} obra(s) social(es)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private ObraSocial? Seleccionada()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdObraSocial"].Value;
        return _ultimaCarga.FirstOrDefault(o => o.IdObraSocial == id);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Recargar();

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Clear();
        Recargar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var f = new FormObraSocialEdit();
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var o = Seleccionada();
        if (o is null)
        {
            MessageBox.Show("Seleccioná una obra social.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormObraSocialEdit(o);
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnToggleEstado_Click(object? sender, EventArgs e)
    {
        var o = Seleccionada();
        if (o is null)
        {
            MessageBox.Show("Seleccioná una obra social.", "Activar / Desactivar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var accion = o.Activo ? "desactivar" : "activar";
        var res = MessageBox.Show(
            $"¿Querés {accion} la obra social '{o.Nombre}'?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res != DialogResult.Yes) return;

        try
        {
            _service.CambiarEstado(o.IdObraSocial, !o.Activo);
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
