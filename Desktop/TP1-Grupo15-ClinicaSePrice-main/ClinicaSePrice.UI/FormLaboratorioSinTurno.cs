using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormLaboratorioSinTurno : Form
{
    private readonly PacienteService    _pacienteService    = new();
    private readonly TipoEstudioService _tipoEstudioService = new();
    private readonly LaboratorioService _laboratorioService = new();

    private Paciente? _pacienteSel;

    public FormLaboratorioSinTurno()
    {
        InitializeComponent();
    }

    private void FormLaboratorioSinTurno_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Recepcionista)) return;
        try
        {
            cmbTipoEstudio.DataSource    = _tipoEstudioService.ListarTodos();
            cmbTipoEstudio.DisplayMember = nameof(TipoEstudio.Nombre);
            cmbTipoEstudio.ValueMember   = nameof(TipoEstudio.IdTipoEstudio);
            cmbTipoEstudio.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private TipoEstudio? TipoSel => cmbTipoEstudio.SelectedItem as TipoEstudio;

    private void cmbTipoEstudio_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (TipoSel is not { } t)
        {
            lblInfo.Text = "";
            return;
        }
        var prep = t.RequiereAyuno
            ? $"⚠ Requiere ayuno. {t.PreparacionPrevia ?? ""}".Trim()
            : (string.IsNullOrWhiteSpace(t.PreparacionPrevia) ? "Sin preparación previa." : t.PreparacionPrevia!);
        lblInfo.Text = $"Sector: {t.Sector}   |   {prep}";
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        var dni = txtDni.Text.Trim();
        if (dni.Length == 0)
        {
            MessageBox.Show("Ingresá un DNI.", "Buscar paciente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _pacienteSel = _pacienteService.BuscarPorDni(dni);
            if (_pacienteSel is null)
            {
                lblPaciente.Text = "No encontrado.";
                var res = MessageBox.Show(
                    $"No existe un paciente con DNI {dni}. ¿Querés registrarlo?",
                    "Paciente no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                    RegistrarPaciente();
            }
            else
            {
                lblPaciente.Text = $"{_pacienteSel.NombreCompleto}  (DNI {_pacienteSel.Dni})";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al buscar paciente:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnRegistrar_Click(object? sender, EventArgs e) => RegistrarPaciente();

    private void RegistrarPaciente()
    {
        using var f = new FormPacienteEdit();
        if (f.ShowDialog(this) == DialogResult.OK && txtDni.Text.Trim().Length > 0)
            btnBuscar_Click(this, EventArgs.Empty);
    }

    private void btnIngresar_Click(object? sender, EventArgs e)
    {
        if (_pacienteSel is null)
        {
            MessageBox.Show("Buscá y seleccioná un paciente.", "Ingresar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (TipoSel is not { } tipo)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Ingresar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"¿Ingresar a la cola sin turno?\n\n" +
            $"Paciente: {_pacienteSel.NombreCompleto}\n" +
            $"Estudio: {tipo.Nombre}\n" +
            $"Sector: {tipo.Sector}",
            "Confirmar ingreso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var numeroOrden = _laboratorioService.IngresarSinTurno(_pacienteSel, tipo);
            MessageBox.Show(
                $"Paciente ingresado a la cola.\n\n" +
                $"Sector: {tipo.Sector}\nNúmero de orden: {numeroOrden}",
                "Ingreso exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _pacienteSel = null;
            txtDni.Clear();
            lblPaciente.Text = "(sin paciente seleccionado)";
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
            MessageBox.Show($"Error al ingresar a la cola:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void txtDni_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            btnBuscar_Click(sender, e);
            e.SuppressKeyPress = true;
        }
    }
}
