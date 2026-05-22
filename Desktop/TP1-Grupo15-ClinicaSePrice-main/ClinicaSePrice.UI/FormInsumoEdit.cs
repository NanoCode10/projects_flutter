using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormInsumoEdit : Form
{
    private readonly InsumoService _service = new();
    private readonly Insumo?       _original;

    public FormInsumoEdit() : this(null) { }

    public FormInsumoEdit(Insumo? insumo)
    {
        InitializeComponent();
        _original = insumo;
        Text = insumo is null ? "Nuevo insumo" : "Modificar insumo";
    }

    private void FormInsumoEdit_Load(object? sender, EventArgs e)
    {
        if (_original is not null)
        {
            txtNombre.Text    = _original.Nombre;
            numActual.Value   = Math.Clamp(_original.StockActual, (int)numActual.Minimum, (int)numActual.Maximum);
            numMinimo.Value   = Math.Clamp(_original.StockMinimo, (int)numMinimo.Minimum, (int)numMinimo.Maximum);
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var i = new Insumo
            {
                IdInsumo    = _original?.IdInsumo ?? 0,
                Nombre      = txtNombre.Text.Trim(),
                StockActual = (int)numActual.Value,
                StockMinimo = (int)numMinimo.Value
            };

            Cursor = Cursors.WaitCursor;
            if (_original is null)
                _service.Registrar(i);
            else
                _service.Actualizar(i);

            DialogResult = DialogResult.OK;
            Close();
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
            MessageBox.Show($"Error al guardar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnCancelar_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
