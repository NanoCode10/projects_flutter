using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormTipoEstudioEdit : Form
{
    private readonly TipoEstudioService _service = new();
    private readonly TipoEstudio?       _original;

    public FormTipoEstudioEdit() : this(null) { }

    public FormTipoEstudioEdit(TipoEstudio? tipo)
    {
        InitializeComponent();
        _original = tipo;
        Text = tipo is null ? "Nuevo tipo de estudio" : "Modificar tipo de estudio";
    }

    private void FormTipoEstudioEdit_Load(object? sender, EventArgs e)
    {
        try
        {
            cmbSector.Items.AddRange(_service.ListarSectores().Cast<object>().ToArray());
        }
        catch { /* sin sectores previos: el combo queda libre */ }

        if (_original is not null)
        {
            txtNombre.Text       = _original.Nombre;
            cmbSector.Text       = _original.Sector;
            chkAyuno.Checked     = _original.RequiereAyuno;
            txtPreparacion.Text  = _original.PreparacionPrevia ?? "";
            numDuracion.Value    = Math.Clamp(_original.DuracionMin, (int)numDuracion.Minimum, (int)numDuracion.Maximum);
        }
        else
        {
            numDuracion.Value = 30;
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var t = new TipoEstudio
            {
                IdTipoEstudio     = _original?.IdTipoEstudio ?? 0,
                Nombre            = txtNombre.Text.Trim(),
                Sector            = cmbSector.Text.Trim(),
                RequiereAyuno     = chkAyuno.Checked,
                PreparacionPrevia = string.IsNullOrWhiteSpace(txtPreparacion.Text) ? null : txtPreparacion.Text.Trim(),
                DuracionMin       = (int)numDuracion.Value
            };

            Cursor = Cursors.WaitCursor;
            if (_original is null)
                _service.Registrar(t);
            else
                _service.Actualizar(t);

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
