using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormProfesionalEdit : Form
{
    private readonly ProfesionalService  _profesionalService = new();
    private readonly EspecialidadService _especialidadService = new();
    private readonly Profesional?        _original;

    public FormProfesionalEdit() : this(null) { }

    public FormProfesionalEdit(Profesional? profesional)
    {
        InitializeComponent();
        _original = profesional;
        Text = profesional is null ? "Nuevo profesional" : "Modificar profesional";
    }

    private void FormProfesionalEdit_Load(object? sender, EventArgs e)
    {
        try
        {
            cmbEspecialidad.DataSource    = _especialidadService.ListarTodas();
            cmbEspecialidad.DisplayMember = nameof(Especialidad.Nombre);
            cmbEspecialidad.ValueMember   = nameof(Especialidad.IdEspecialidad);
            cmbEspecialidad.SelectedIndex = -1;

            if (_original is not null)
                Volcar(_original);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private void Volcar(Profesional p)
    {
        txtDni.Text       = p.Dni;
        txtNombre.Text    = p.Nombre;
        txtApellido.Text  = p.Apellido;
        txtTelefono.Text  = p.Telefono ?? "";
        txtEmail.Text     = p.Email ?? "";
        txtMatricula.Text = p.Matricula;
        cmbEspecialidad.SelectedValue = p.Especialidad.IdEspecialidad;
        chkActivo.Checked = p.Activo;

        if (p.FechaNacimiento.HasValue)
        {
            chkFechaNac.Checked = true;
            dtpFechaNac.Value   = p.FechaNacimiento.Value;
        }
        else
        {
            chkFechaNac.Checked = false;
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cmbEspecialidad.SelectedValue is null)
                throw new ArgumentException("Debe seleccionar una especialidad.");

            var profesional = new Profesional
            {
                IdProfesional   = _original?.IdProfesional ?? 0,
                IdPersona       = _original?.IdPersona     ?? 0,
                Dni             = txtDni.Text.Trim(),
                Nombre          = txtNombre.Text.Trim(),
                Apellido        = txtApellido.Text.Trim(),
                Telefono        = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Email           = string.IsNullOrWhiteSpace(txtEmail.Text)    ? null : txtEmail.Text.Trim(),
                FechaNacimiento = chkFechaNac.Checked ? dtpFechaNac.Value.Date : null,
                Matricula       = txtMatricula.Text.Trim(),
                Activo          = chkActivo.Checked,
                Especialidad    = new Especialidad
                {
                    IdEspecialidad = (int)cmbEspecialidad.SelectedValue,
                    Nombre         = cmbEspecialidad.Text
                }
            };

            Cursor = Cursors.WaitCursor;
            if (_original is null)
                _profesionalService.Registrar(profesional);
            else
                _profesionalService.Actualizar(profesional);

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
