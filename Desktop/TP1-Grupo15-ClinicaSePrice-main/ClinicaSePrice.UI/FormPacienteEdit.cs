using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormPacienteEdit : Form
{
    private readonly PacienteService    _pacienteService    = new();
    private readonly ObraSocialService  _obraSocialService  = new();
    private readonly Paciente?          _pacienteOriginal;

    public FormPacienteEdit() : this(null) { }

    public FormPacienteEdit(Paciente? paciente)
    {
        InitializeComponent();
        _pacienteOriginal = paciente;
        Text = paciente is null ? "Nuevo paciente" : "Modificar paciente";
    }

    private void FormPacienteEdit_Load(object? sender, EventArgs e)
    {
        try
        {
            CargarObrasSociales();
            if (_pacienteOriginal is not null)
                VolcarPaciente(_pacienteOriginal);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void CargarObrasSociales()
    {
        var lista = new List<ObraSocial>
        {
            new() { IdObraSocial = 0, Nombre = "(Sin obra social - particular)" }
        };
        lista.AddRange(_obraSocialService.ListarActivas());

        cmbObraSocial.DataSource    = lista;
        cmbObraSocial.DisplayMember = nameof(ObraSocial.Nombre);
        cmbObraSocial.ValueMember   = nameof(ObraSocial.IdObraSocial);
        cmbObraSocial.SelectedIndex = 0;
    }

    private void VolcarPaciente(Paciente p)
    {
        txtDni.Text       = p.Dni;
        txtNombre.Text    = p.Nombre;
        txtApellido.Text  = p.Apellido;
        txtTelefono.Text  = p.Telefono ?? "";
        txtEmail.Text     = p.Email ?? "";

        if (p.FechaNacimiento.HasValue)
        {
            chkFechaNac.Checked = true;
            dtpFechaNac.Value   = p.FechaNacimiento.Value;
        }
        else
        {
            chkFechaNac.Checked = false;
        }

        cmbObraSocial.SelectedValue = p.ObraSocial?.IdObraSocial ?? 0;
        txtAfiliado.Text            = p.NumeroAfiliado ?? "";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var idOs = (int)(cmbObraSocial.SelectedValue ?? 0);
            ObraSocial? os = idOs > 0
                ? new ObraSocial { IdObraSocial = idOs, Nombre = cmbObraSocial.Text }
                : null;

            var paciente = new Paciente
            {
                IdPaciente      = _pacienteOriginal?.IdPaciente ?? 0,
                IdPersona       = _pacienteOriginal?.IdPersona  ?? 0,
                Dni             = txtDni.Text.Trim(),
                Nombre          = txtNombre.Text.Trim(),
                Apellido        = txtApellido.Text.Trim(),
                Telefono        = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Email           = string.IsNullOrWhiteSpace(txtEmail.Text)    ? null : txtEmail.Text.Trim(),
                FechaNacimiento = chkFechaNac.Checked ? dtpFechaNac.Value.Date : null,
                ObraSocial      = os,
                NumeroAfiliado  = string.IsNullOrWhiteSpace(txtAfiliado.Text) ? null : txtAfiliado.Text.Trim()
            };

            Cursor = Cursors.WaitCursor;
            if (_pacienteOriginal is null)
                _pacienteService.Registrar(paciente);
            else
                _pacienteService.Actualizar(paciente);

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

    private void chkFechaNac_CheckedChanged(object? sender, EventArgs e) =>
        dtpFechaNac.Enabled = chkFechaNac.Checked;
}
