using ClinicaSePrice.Entidades;
using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormPrincipal : Form
{
    public FormPrincipal()
    {
        InitializeComponent();
        var u = SesionActual.Usuario;
        lblBienvenida.Text = u is null
            ? "Sin sesión"
            : $"Sesión: {u.Persona.NombreCompleto}  ({u.Rol.Nombre})";
        ConfigurarMenuPorRol();
    }

    private void ConfigurarMenuPorRol()
    {
        var rol = SesionActual.RolActual;

        // El superadmin ve y entra a todos los módulos sin restricción.
        // Los botones viven dentro de los GroupBox, hay que recorrer en profundidad.
        if (rol == Roles.Superadmin)
        {
            HabilitarTodos(this);
            return;
        }

        btnPacientes.Enabled       = rol is Roles.Administrativo or Roles.Recepcionista;
        btnProfesionales.Enabled   = rol == Roles.Administrativo;
        btnAgenda.Enabled          = rol == Roles.Administrativo;
        btnTiposEstudio.Enabled    = rol == Roles.Administrativo;
        btnInsumos.Enabled         = rol == Roles.Administrativo;
        btnObrasSociales.Enabled   = rol == Roles.Administrativo;
        btnTomarTurno.Enabled        = rol is Roles.Administrativo or Roles.Recepcionista or Roles.Paciente;
        btnTomarTurnoEstudio.Enabled = rol is Roles.Administrativo or Roles.Recepcionista or Roles.Paciente;
        btnAcreditarTurno.Enabled  = rol == Roles.Recepcionista;
        btnAcreditarEstudio.Enabled= rol == Roles.Recepcionista;
        btnLabSinTurno.Enabled     = rol == Roles.Recepcionista;
        btnLlamador.Enabled        = rol == Roles.Medico;
        btnAtencionEstudios.Enabled= rol is Roles.Medico or Roles.Tecnico;
        btnHistoriaClinica.Enabled = rol == Roles.Medico;
        btnEstudios.Enabled        = rol == Roles.Medico;
    }

    private static void HabilitarTodos(Control contenedor)
    {
        foreach (Control c in contenedor.Controls)
        {
            if (c is Button b) b.Enabled = true;
            if (c.HasChildren) HabilitarTodos(c);
        }
    }

    private void btnSalir_Click(object? sender, EventArgs e) => Close();

    private void btnPacientes_Click(object? sender, EventArgs e)
    {
        using var f = new FormPacientes();
        f.ShowDialog(this);
    }

    private void btnProfesionales_Click(object? sender, EventArgs e)
    {
        using var f = new FormProfesionales();
        f.ShowDialog(this);
    }

    private void btnAgenda_Click(object? sender, EventArgs e)
    {
        using var f = new FormAgenda();
        f.ShowDialog(this);
    }

    private void btnTiposEstudio_Click(object? sender, EventArgs e)
    {
        using var f = new FormTiposEstudio();
        f.ShowDialog(this);
    }

    private void btnInsumos_Click(object? sender, EventArgs e)
    {
        using var f = new FormInsumos();
        f.ShowDialog(this);
    }

    private void btnObrasSociales_Click(object? sender, EventArgs e)
    {
        using var f = new FormObrasSociales();
        f.ShowDialog(this);
    }

    private void btnTomarTurno_Click(object? sender, EventArgs e)
    {
        using var f = new FormTomarTurno();
        f.ShowDialog(this);
    }

    private void btnTomarTurnoEstudio_Click(object? sender, EventArgs e)
    {
        using var f = new FormTomarTurnoEstudio();
        f.ShowDialog(this);
    }

    private void btnAcreditarTurno_Click(object? sender, EventArgs e)
    {
        using var f = new FormAcreditarTurno();
        f.ShowDialog(this);
    }

    private void btnAcreditarEstudio_Click(object? sender, EventArgs e)
    {
        using var f = new FormAcreditarTurno(TipoTurno.ESTUDIO);
        f.ShowDialog(this);
    }

    private void btnLabSinTurno_Click(object? sender, EventArgs e)
    {
        using var f = new FormLaboratorioSinTurno();
        f.ShowDialog(this);
    }

    private void btnEstudios_Click(object? sender, EventArgs e)
    {
        using var f = new FormSolicitarEstudio();
        f.ShowDialog(this);
    }

    private void btnLlamador_Click(object? sender, EventArgs e)
    {
        using var f = new FormLlamador();
        f.ShowDialog(this);
    }

    private void btnAtencionEstudios_Click(object? sender, EventArgs e)
    {
        using var f = new FormLlamador(ModoLlamador.Estudio);
        f.ShowDialog(this);
    }

    private void btnHistoriaClinica_Click(object? sender, EventArgs e)
    {
        using var f = new FormHistoriaClinica();
        f.ShowDialog(this);
    }

    private void btnStub_Click(object? sender, EventArgs e)
    {
        if (sender is Button b)
            MessageBox.Show($"Pendiente de implementar: {b.Text}", "TODO",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
