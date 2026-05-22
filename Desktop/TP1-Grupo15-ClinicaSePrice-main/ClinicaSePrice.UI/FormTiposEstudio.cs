using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.UI;

public partial class FormTiposEstudio : Form
{
    private readonly TipoEstudioService _service = new();
    private List<TipoEstudio> _ultimaCarga = new();

    public FormTiposEstudio()
    {
        InitializeComponent();
    }

    private void FormTiposEstudio_Load(object? sender, EventArgs e)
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
            grid.DataSource = _ultimaCarga.Select(t => new
            {
                t.IdTipoEstudio,
                t.Nombre,
                t.Sector,
                Ayuno       = t.RequiereAyuno ? "Sí" : "No",
                Preparacion = t.PreparacionPrevia ?? "-",
                DuracionMin = t.DuracionMin
            }).ToList();

            if (grid.Columns["IdTipoEstudio"] is { } col)
                col.Visible = false;

            lblTotal.Text = $"{_ultimaCarga.Count} tipo(s) de estudio";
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

    private TipoEstudio? Seleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdTipoEstudio"].Value;
        return _ultimaCarga.FirstOrDefault(t => t.IdTipoEstudio == id);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Recargar();

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Clear();
        Recargar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var f = new FormTipoEstudioEdit();
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var t = Seleccionado();
        if (t is null)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormTipoEstudioEdit(t);
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        var t = Seleccionado();
        if (t is null)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Eliminar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"¿Eliminar el tipo de estudio '{t.Nombre}'?\n\n" +
            "Si tiene turnos o estudios asociados, la operación será rechazada.",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        try
        {
            _service.Eliminar(t.IdTipoEstudio);
            Recargar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show(
                "No se puede eliminar: el tipo de estudio está en uso por turnos u órdenes.",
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
