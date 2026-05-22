using ClinicaSePrice.DAL;

namespace ClinicaSePrice.UI;

public partial class FormConexionDB : Form
{
    public FormConexionDB()
    {
        InitializeComponent();
    }

    private void FormConexionDB_Load(object? sender, EventArgs e)
    {
        var cfg = ConexionDB.ObtenerConfiguracion();
        txtServidor.Text = cfg.Servidor;
        txtBaseDatos.Text = cfg.BaseDatos;
        txtUsuario.Text = cfg.Usuario;
        txtPassword.Text = cfg.Password;
        nudPuerto.Value = cfg.Puerto;
    }

    private ConexionDbConfig LeerConfiguracion() => new()
    {
        Servidor = txtServidor.Text,
        BaseDatos = txtBaseDatos.Text,
        Usuario = txtUsuario.Text,
        Password = txtPassword.Text,
        Puerto = Decimal.ToInt32(nudPuerto.Value)
    };

    private void btnTest_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            ConexionDB.ProbarConexion(LeerConfiguracion());
            MessageBox.Show("La conexión fue exitosa.", "Conexión",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo conectar:\n\n{ex.Message}", "Conexión",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnAceptar_Click(object? sender, EventArgs e)
    {
        try
        {
            ConexionDB.GuardarConfiguracion(LeerConfiguracion());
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
            MessageBox.Show($"No se pudo guardar la configuración:\n\n{ex.Message}",
                "Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => Close();
}
