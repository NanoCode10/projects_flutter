using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormSolicitarEstudio : Form
{
    private readonly PacienteService      _pacienteService = new();
    private readonly TipoEstudioService   _tipoEstudioSvc  = new();
    private readonly ProfesionalService   _profService     = new();
    private readonly OrdenServicioService _ordenService    = new();

    private Paciente?    _pacienteSel;
    private Profesional? _profesional;

    public FormSolicitarEstudio()
    {
        InitializeComponent();
    }

    private void FormSolicitarEstudio_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Medico)) return;
        try
        {
            var u = SesionActual.Usuario;
            _profesional = u is null ? null : _profService.BuscarPorIdPersona(u.Persona.IdPersona);
            lblProfesional.Text = _profesional is null
                ? $"{u?.Persona.NombreCompleto} (sin ficha de profesional)"
                : $"Solicitante: {_profesional.NombreCompleto} - {_profesional.Especialidad.Nombre}";

            cmbTipoEstudio.DataSource    = _tipoEstudioSvc.ListarTodos();
            cmbTipoEstudio.DisplayMember = nameof(TipoEstudio.Nombre);
            cmbTipoEstudio.ValueMember   = nameof(TipoEstudio.IdTipoEstudio);
            cmbTipoEstudio.SelectedIndex = -1;

            cmbSectorOrigen.DataSource = Enum.GetValues<SectorOrigen>();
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
        lblInfo.Text = t.RequiereAyuno
            ? $"⚠ Sector destino: {t.Sector}. Requiere ayuno — la preparación es obligatoria."
            : $"Sector destino: {t.Sector}. Sin preparación obligatoria.";

        // Autocompletar preparación sugerida desde el tipo de estudio.
        if (string.IsNullOrWhiteSpace(txtPreparacion.Text) && !string.IsNullOrWhiteSpace(t.PreparacionPrevia))
            txtPreparacion.Text = t.PreparacionPrevia;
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

    private void btnGenerar_Click(object? sender, EventArgs e)
    {
        if (_pacienteSel is null)
        {
            MessageBox.Show("Buscá y seleccioná un paciente.", "Generar orden",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (TipoSel is not { } tipo)
        {
            MessageBox.Show("Seleccioná un tipo de estudio.", "Generar orden",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (cmbSectorOrigen.SelectedItem is not SectorOrigen sector)
        {
            MessageBox.Show("Seleccioná el sector de origen.", "Generar orden",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var orden = new OrdenServicio
        {
            Paciente               = _pacienteSel,
            TipoEstudio            = tipo,
            ProfesionalSolicitante = _profesional ?? new Profesional(),
            SectorOrigen           = sector,
            Ubicacion              = txtUbicacion.Text,
            Preparacion            = txtPreparacion.Text
        };

        try
        {
            Cursor = Cursors.WaitCursor;
            var numeroOrden = _ordenService.Solicitar(orden);
            MessageBox.Show(
                $"Orden de estudio generada y encolada.\n\n" +
                $"Estudio: {tipo.Nombre}\nSector: {tipo.Sector}\n" +
                $"Número de orden: {numeroOrden}",
                "Orden generada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _pacienteSel = null;
            txtDni.Clear();
            lblPaciente.Text   = "(sin paciente seleccionado)";
            txtUbicacion.Clear();
            txtPreparacion.Clear();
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
            MessageBox.Show($"Error al generar la orden:\n\n{ex.Message}",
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
