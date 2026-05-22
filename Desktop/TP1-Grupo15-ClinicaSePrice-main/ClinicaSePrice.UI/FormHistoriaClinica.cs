using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormHistoriaClinica : Form
{
    private readonly HistoriaClinicaService _hcService  = new();
    private readonly PacienteService        _pacService = new();

    private readonly bool      _modoAtencion;
    private readonly int       _idProfesional;
    private readonly int?      _idTurno;
    private readonly int?      _idCola;

    private Paciente?        _paciente;
    private HistoriaClinica? _historia;

    // Modo consulta (desde el menú): buscador por DNI, solo lectura.
    public FormHistoriaClinica()
    {
        InitializeComponent();
        _modoAtencion = false;
    }

    // Modo atención (desde el llamador): paciente fijo, registra atención.
    public FormHistoriaClinica(Paciente paciente, int idProfesional, int? idTurno, int? idCola)
    {
        InitializeComponent();
        _modoAtencion  = true;
        _paciente      = paciente;
        _idProfesional = idProfesional;
        _idTurno       = idTurno;
        _idCola        = idCola;
    }

    private void FormHistoriaClinica_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Medico)) return;
        pnlBuscar.Visible    = !_modoAtencion;
        grpNuevaAtencion.Visible = _modoAtencion;

        if (_modoAtencion)
        {
            Text = "Atención médica (CU-A-003)";
            CargarHistoria();
        }
        else
        {
            Text = "Historia clínica (consulta)";
        }
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        var dni = txtDni.Text.Trim();
        if (dni.Length == 0) return;

        try
        {
            _paciente = _pacService.BuscarPorDni(dni);
            if (_paciente is null)
            {
                MessageBox.Show("Paciente no encontrado.", "Buscar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblPaciente.Text = "(sin paciente)";
                grid.DataSource = null;
                txtDetalle.Clear();
                return;
            }
            CargarHistoria();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al buscar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CargarHistoria()
    {
        if (_paciente is null) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            lblPaciente.Text = $"Paciente: {_paciente.NombreCompleto}  (DNI {_paciente.Dni})";
            _historia = _hcService.ObtenerHistoria(_paciente.IdPaciente);

            grid.DataSource = _historia.Entradas.Select(en => new
            {
                en.IdEntrada,
                Fecha       = en.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                Profesional = en.Profesional.NombreCompleto,
                Especialidad= en.Profesional.Especialidad.Nombre,
                Diagnostico = Resumen(en.Diagnostico)
            }).ToList();

            if (grid.Columns["IdEntrada"] is { } col)
                col.Visible = false;

            lblEntradas.Text = _historia.Entradas.Count == 0
                ? "Sin atenciones registradas."
                : $"{_historia.Entradas.Count} atención(es) registrada(s)";
            txtDetalle.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar la historia clínica:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private static string Resumen(string? s) =>
        string.IsNullOrWhiteSpace(s) ? "-"
        : s.Length <= 60 ? s : s[..57] + "...";

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_historia is null || grid.CurrentRow is null) { txtDetalle.Clear(); return; }
        var id = (int)grid.CurrentRow.Cells["IdEntrada"].Value;
        var en = _historia.Entradas.FirstOrDefault(x => x.IdEntrada == id);
        if (en is null) { txtDetalle.Clear(); return; }

        txtDetalle.Text = string.Join(Environment.NewLine, new[]
        {
            $"Fecha: {en.FechaHora:dd/MM/yyyy HH:mm}",
            $"Profesional: {en.Profesional.NombreCompleto} ({en.Profesional.Especialidad.Nombre})",
            "",
            $"Síntomas: {en.Sintomas ?? "-"}",
            $"Diagnóstico: {en.Diagnostico ?? "-"}",
            $"Tratamiento: {en.Tratamiento ?? "-"}",
            $"Observaciones: {en.Observaciones ?? "-"}"
        });
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (_paciente is null) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _hcService.RegistrarAtencion(
                _paciente.IdPaciente, _idProfesional,
                txtSintomas.Text, txtDiagnostico.Text,
                txtTratamiento.Text, txtObservaciones.Text,
                _idTurno, _idCola);

            MessageBox.Show("Atención registrada en la historia clínica.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al registrar la atención:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
