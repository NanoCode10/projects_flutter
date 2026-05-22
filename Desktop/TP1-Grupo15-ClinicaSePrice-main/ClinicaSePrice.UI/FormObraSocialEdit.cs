using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormObraSocialEdit : Form
{
    private readonly ObraSocialService _service = new();
    private readonly ObraSocial?       _original;

    public FormObraSocialEdit() : this(null) { }

    public FormObraSocialEdit(ObraSocial? os)
    {
        InitializeComponent();
        _original = os;
        Text = os is null ? "Nueva obra social" : "Modificar obra social";
    }

    private void FormObraSocialEdit_Load(object? sender, EventArgs e)
    {
        if (_original is not null)
        {
            txtNombre.Text    = _original.Nombre;
            chkActiva.Checked = _original.Activo;
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var os = new ObraSocial
            {
                IdObraSocial = _original?.IdObraSocial ?? 0,
                Nombre       = txtNombre.Text.Trim(),
                Activo       = chkActiva.Checked
            };

            Cursor = Cursors.WaitCursor;
            if (_original is null)
                _service.Registrar(os);
            else
                _service.Actualizar(os);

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
