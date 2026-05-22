using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormAgendaEdit : Form
{
    private readonly AgendaService _service = new();
    private readonly int           _idProfesional;
    private readonly Agenda?       _original;

    public FormAgendaEdit(int idProfesional) : this(idProfesional, null) { }

    public FormAgendaEdit(int idProfesional, Agenda? agenda)
    {
        InitializeComponent();
        _idProfesional = idProfesional;
        _original = agenda;
        Text = agenda is null ? "Nuevo bloque de agenda" : "Modificar bloque de agenda";
    }

    private void FormAgendaEdit_Load(object? sender, EventArgs e)
    {
        cmbDia.DataSource = Enum.GetValues<DiaSemana>();

        if (_original is not null)
        {
            cmbDia.SelectedItem  = _original.DiaSemana;
            dtpInicio.Value      = DateTime.Today.Add(_original.HoraInicio);
            dtpFin.Value         = DateTime.Today.Add(_original.HoraFin);
            numDuracion.Value    = _original.DuracionTurnoMin;
            txtConsultorio.Text  = _original.Consultorio ?? "";
        }
        else
        {
            cmbDia.SelectedItem  = DiaSemana.Lunes;
            dtpInicio.Value      = DateTime.Today.AddHours(8);
            dtpFin.Value         = DateTime.Today.AddHours(12);
            numDuracion.Value    = 20;
        }
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        try
        {
            var agenda = new Agenda
            {
                IdAgenda         = _original?.IdAgenda ?? 0,
                IdProfesional    = _idProfesional,
                DiaSemana        = (DiaSemana)cmbDia.SelectedItem!,
                HoraInicio       = dtpInicio.Value.TimeOfDay,
                HoraFin          = dtpFin.Value.TimeOfDay,
                DuracionTurnoMin = (int)numDuracion.Value,
                Consultorio      = string.IsNullOrWhiteSpace(txtConsultorio.Text)
                                   ? null : txtConsultorio.Text.Trim()
            };

            Cursor = Cursors.WaitCursor;
            if (_original is null)
                _service.Registrar(agenda);
            else
                _service.Actualizar(agenda);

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
