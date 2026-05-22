using System.ComponentModel;
using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormRealizarEstudio : Form
{
    private readonly EstudioService     _estudioService = new();
    private readonly TipoEstudioService _tipoSvc        = new();
    private readonly InsumoService      _insumoSvc      = new();

    private readonly ColaEspera   _cola;
    private readonly Profesional? _profesional;
    private TipoEstudio?          _tipoResuelto;

    private sealed class FilaInsumo
    {
        public int    IdInsumo    { get; init; }
        public string Insumo      { get; init; } = "";
        public int    Stock       { get; init; }
        public int    Cantidad    { get; set; }
    }

    private BindingList<FilaInsumo> _filas = new();

    public FormRealizarEstudio(ColaEspera cola, Profesional? profesional)
    {
        InitializeComponent();
        _cola = cola;
        _profesional = profesional;
    }

    private void FormRealizarEstudio_Load(object? sender, EventArgs e)
    {
        lblPaciente.Text = $"Paciente: {_cola.Paciente.NombreCompleto}  (DNI {_cola.Paciente.Dni})  —  N° {_cola.NumeroOrden}";

        try
        {
            _tipoResuelto = _estudioService.ResolverTipoEstudio(_cola);
            if (_tipoResuelto is not null)
            {
                cmbTipo.DataSource = new List<TipoEstudio> { _tipoResuelto };
                cmbTipo.DisplayMember = nameof(TipoEstudio.Nombre);
                cmbTipo.Enabled = false;
                lblTipoInfo.Text = $"Estudio (de turno/orden): {_tipoResuelto.Nombre} — Sector {_tipoResuelto.Sector}";
            }
            else
            {
                // Walk-in: el operador elige el tipo (filtrado por el sector de la cola).
                var porSector = _tipoSvc.ListarTodos()
                    .Where(t => string.Equals(t.Sector, _cola.Sector, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var fuente = porSector.Count > 0 ? porSector : _tipoSvc.ListarTodos();
                cmbTipo.DataSource    = fuente;
                cmbTipo.DisplayMember = nameof(TipoEstudio.Nombre);
                cmbTipo.ValueMember   = nameof(TipoEstudio.IdTipoEstudio);
                cmbTipo.Enabled = true;
                lblTipoInfo.Text = "Ingreso sin turno: seleccioná el estudio realizado.";
            }

            _filas = new BindingList<FilaInsumo>(_insumoSvc.ListarTodos()
                .Select(i => new FilaInsumo
                {
                    IdInsumo = i.IdInsumo,
                    Insumo   = i.Nombre,
                    Stock    = i.StockActual,
                    Cantidad = 0
                }).ToList());

            grid.DataSource = _filas;
            grid.Columns["IdInsumo"].Visible = false;
            grid.Columns["Insumo"].ReadOnly  = true;
            grid.Columns["Stock"].ReadOnly   = true;
            grid.Columns["Insumo"].HeaderText   = "Insumo";
            grid.Columns["Stock"].HeaderText    = "Stock actual";
            grid.Columns["Cantidad"].HeaderText = "Cantidad usada";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar el formulario:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private TipoEstudio? TipoSeleccionado =>
        _tipoResuelto ?? cmbTipo.SelectedItem as TipoEstudio;

    private void btnRegistrar_Click(object? sender, EventArgs e)
    {
        if (TipoSeleccionado is not { } tipo)
        {
            MessageBox.Show("Seleccioná el tipo de estudio.", "Registrar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        grid.EndEdit();
        var invalidas = _filas.Where(f => f.Cantidad < 0).ToList();
        if (invalidas.Count > 0)
        {
            MessageBox.Show("Las cantidades no pueden ser negativas.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var insumos = _filas.Where(f => f.Cantidad > 0)
            .ToDictionary(f => f.IdInsumo, f => f.Cantidad);

        var resumen = insumos.Count == 0
            ? "Sin consumo de insumos."
            : string.Join(", ", _filas.Where(f => f.Cantidad > 0)
                .Select(f => $"{f.Insumo} x{f.Cantidad}"));

        var confirm = MessageBox.Show(
            $"¿Registrar el estudio?\n\n" +
            $"Paciente: {_cola.Paciente.NombreCompleto}\n" +
            $"Estudio: {tipo.Nombre}\n" +
            $"Insumos: {resumen}",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var comprobante = _estudioService.RegistrarEstudio(
                _cola, tipo, _profesional!, txtObservaciones.Text, insumos);

            MessageBox.Show(
                $"Estudio registrado.\n\nComprobante: {comprobante}",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show($"Error al registrar el estudio:\n\n{ex.Message}",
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
