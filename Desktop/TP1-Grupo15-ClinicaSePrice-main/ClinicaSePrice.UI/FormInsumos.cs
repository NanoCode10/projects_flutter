using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;
using MySql.Data.MySqlClient;

namespace ClinicaSePrice.UI;

public partial class FormInsumos : Form
{
    private readonly InsumoService _service = new();
    private List<Insumo> _ultimaCarga = new();

    public FormInsumos()
    {
        InitializeComponent();
    }

    private void FormInsumos_Load(object? sender, EventArgs e)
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
            grid.DataSource = _ultimaCarga.Select(i => new
            {
                i.IdInsumo,
                i.Nombre,
                StockActual = i.StockActual,
                StockMinimo = i.StockMinimo,
                Estado      = i.BajoStock ? "BAJO STOCK" : "OK"
            }).ToList();

            if (grid.Columns["IdInsumo"] is { } col)
                col.Visible = false;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells["Estado"].Value?.ToString() == "BAJO STOCK")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
            }

            lblTotal.Text = $"{_ultimaCarga.Count} insumo(s)  —  " +
                            $"{_ultimaCarga.Count(i => i.BajoStock)} bajo stock";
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

    private Insumo? Seleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdInsumo"].Value;
        return _ultimaCarga.FirstOrDefault(i => i.IdInsumo == id);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Recargar();

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        txtBuscar.Clear();
        Recargar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var f = new FormInsumoEdit();
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnModificar_Click(object? sender, EventArgs e)
    {
        var i = Seleccionado();
        if (i is null)
        {
            MessageBox.Show("Seleccioná un insumo.", "Modificar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var f = new FormInsumoEdit(i);
        if (f.ShowDialog(this) == DialogResult.OK)
            Recargar();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        var i = Seleccionado();
        if (i is null)
        {
            MessageBox.Show("Seleccioná un insumo.", "Eliminar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"¿Eliminar el insumo '{i.Nombre}'?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        try
        {
            _service.Eliminar(i.IdInsumo);
            Recargar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show(
                "No se puede eliminar: el insumo está asociado a estudios realizados.",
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
