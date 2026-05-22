using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

// Autogestión: un paciente nuevo se registra solo desde el login.
public partial class FormRegistroPaciente : Form
{
    private readonly ObraSocialService  _obraSocialService = new();
    private readonly AutogestionService _autogestion       = new();

    public FormRegistroPaciente()
    {
        InitializeComponent();
    }

    private void FormRegistroPaciente_Load(object? sender, EventArgs e)
    {
        try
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
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void btnRegistrar_Click(object? sender, EventArgs e)
    {
        try
        {
            var idOs = (int)(cmbObraSocial.SelectedValue ?? 0);
            ObraSocial? os = idOs > 0
                ? new ObraSocial { IdObraSocial = idOs, Nombre = cmbObraSocial.Text }
                : null;

            var paciente = new Paciente
            {
                Dni             = txtDni.Text.Trim(),
                Nombre          = txtNombre.Text.Trim(),
                Apellido        = txtApellido.Text.Trim(),
                Telefono        = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Email           = string.IsNullOrWhiteSpace(txtEmail.Text)    ? null : txtEmail.Text.Trim(),
                FechaNacimiento = chkFechaNac.Checked ? dtpFechaNac.Value.Date : null,
                ObraSocial      = os,
                NumeroAfiliado  = string.IsNullOrWhiteSpace(txtAfiliado.Text) ? null : txtAfiliado.Text.Trim()
            };

            if (txtPassword.Text != txtPassword2.Text)
                throw new ArgumentException("Las contraseñas no coinciden.");

            Cursor = Cursors.WaitCursor;
            _autogestion.RegistrarPaciente(paciente, txtUsuario.Text, txtPassword.Text);

            MessageBox.Show(
                $"Registro exitoso.\n\nYa podés iniciar sesión con el usuario '{txtUsuario.Text.Trim()}'.",
                "Cuenta creada", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show($"Error al registrar:\n\n{ex.Message}",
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
