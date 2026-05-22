using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public enum ModoLlamador { Consultorio, Estudio }

public partial class FormLlamador : Form
{
    private readonly LlamadorService    _llamador    = new();
    private readonly ProfesionalService _profService = new();

    private Profesional?      _profesional;
    private List<ColaEspera>  _cola = new();
    private readonly ModoLlamador _modo;

    public FormLlamador() : this(ModoLlamador.Consultorio) { }

    public FormLlamador(ModoLlamador modo)
    {
        InitializeComponent();
        _modo = modo;
        Text = modo == ModoLlamador.Estudio
            ? "Atención de estudios (CU-B-003)"
            : "Llamador / Cola de espera (CU-A-003)";
    }

    private void FormLlamador_Load(object? sender, EventArgs e)
    {
        if (!AccesoForm.Verificar(this, Roles.Medico, Roles.Tecnico)) return;
        var u = SesionActual.Usuario;
        if (u is null)
        {
            MessageBox.Show("No hay sesión activa.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        _profesional = _profService.BuscarPorIdPersona(u.Persona.IdPersona);
        lblProfesional.Text = _profesional is null
            ? $"{u.Persona.NombreCompleto} (sin ficha de profesional)"
            : $"Profesional: {_profesional.NombreCompleto} - {_profesional.Especialidad.Nombre}";

        RecargarSectores();
    }

    private void RecargarSectores()
    {
        try
        {
            var seleccionPrevia = cmbSector.SelectedItem as string;
            var sectores = _llamador.ListarSectores();
            cmbSector.DataSource = sectores;

            if (seleccionPrevia is not null && sectores.Contains(seleccionPrevia))
                cmbSector.SelectedItem = seleccionPrevia;
            else
                cmbSector.SelectedIndex = sectores.Count > 0 ? 0 : -1;

            if (sectores.Count == 0)
            {
                _cola = new();
                grid.DataSource = null;
                lblEstado.Text = "No hay pacientes en espera en ningún sector hoy.";
            }
            else
            {
                RecargarCola();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar sectores:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RecargarCola()
    {
        if (cmbSector.SelectedItem is not string sector) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _cola = _llamador.ListarCola(sector);
            grid.DataSource = _cola.Select(c => new
            {
                c.IdCola,
                Nro      = c.NumeroOrden,
                Paciente = c.Paciente.NombreCompleto,
                DNI      = c.Paciente.Dni,
                Estado   = c.Estado.ToString(),
                Ingreso  = c.FechaIngreso.ToString("HH:mm")
            }).ToList();

            if (grid.Columns["IdCola"] is { } col)
                col.Visible = false;

            lblEstado.Text = $"{_cola.Count} paciente(s) en la cola de '{sector}'";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al cargar la cola:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private ColaEspera? Seleccionado()
    {
        if (grid.CurrentRow is null) return null;
        var id = (int)grid.CurrentRow.Cells["IdCola"].Value;
        return _cola.FirstOrDefault(c => c.IdCola == id);
    }

    private void cmbSector_SelectedIndexChanged(object? sender, EventArgs e) => RecargarCola();

    private void btnRefrescar_Click(object? sender, EventArgs e) => RecargarSectores();

    private void btnLlamarSiguiente_Click(object? sender, EventArgs e)
    {
        if (cmbSector.SelectedItem is not string sector)
        {
            MessageBox.Show("Seleccioná un sector.", "Llamar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var llamado = _llamador.LlamarSiguiente(sector);
            if (llamado is null)
            {
                MessageBox.Show("No hay pacientes en espera en este sector.", "Llamar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RecargarCola();
            MessageBox.Show(
                $"Llamando al Nº {llamado.NumeroOrden}: {llamado.Paciente.NombreCompleto}",
                "Paciente llamado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al llamar:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAtender_Click(object? sender, EventArgs e)
    {
        var c = Seleccionado();
        if (c is null)
        {
            MessageBox.Show("Seleccioná un paciente de la cola.", "Atender",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_profesional is null)
        {
            MessageBox.Show(
                "Tu usuario no tiene una ficha de profesional asociada; no podés registrar atenciones.",
                "Atender", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (c.Estado == EstadoCola.FINALIZADO)
        {
            MessageBox.Show("Esa atención ya fue finalizada.", "Atender",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _llamador.MarcarEnAtencion(c.IdCola);
            if (_modo == ModoLlamador.Estudio)
            {
                using var f = new FormRealizarEstudio(c, _profesional);
                f.ShowDialog(this);
            }
            else
            {
                using var f = new FormHistoriaClinica(c.Paciente, _profesional.IdProfesional,
                    c.IdTurno, c.IdCola);
                f.ShowDialog(this);
            }
            RecargarCola();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "No permitido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al atender:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAusente_Click(object? sender, EventArgs e)
    {
        var c = Seleccionado();
        if (c is null)
        {
            MessageBox.Show("Seleccioná un paciente de la cola.", "Ausente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"¿Marcar como AUSENTE al Nº {c.NumeroOrden} ({c.Paciente.NombreCompleto})?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        try
        {
            _llamador.MarcarAusente(c.IdCola);
            RecargarCola();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCerrar_Click(object? sender, EventArgs e) => Close();
}
