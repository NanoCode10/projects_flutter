using ClinicaSePrice.Servicios;

namespace ClinicaSePrice.UI;

public partial class FormLogin : Form
{
    private readonly AuthService _authService = new();

    public FormLogin()
    {
        InitializeComponent();
        CargarImagenLogin();
        ConfigurarPlaceholders();
        AplicarBordesRedondeadosImagen();
        Shown += FormLogin_Shown;
    }

    private void FormLogin_Shown(object? sender, EventArgs e) => btnIngresar.Focus();

    private void CargarImagenLogin()
    {
        var candidatos = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "logo.png"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Assets", "logo.png"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "docs", "img", "logo.png")
        };

        var ruta = candidatos.FirstOrDefault(File.Exists);
        if (ruta is null) return;

        using var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read);
        picVisual.Image = Image.FromStream(fs);
    }

    private void AplicarBordesRedondeadosImagen()
    {
        var radio = 26;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        var rect = picVisual.ClientRectangle;
        var d = radio * 2;

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        picVisual.Region = new Region(path);
    }

    private void ConfigurarPlaceholders()
    {
        SetPlaceholder(txtUsuario, "Usuario");
        SetPlaceholder(txtPassword, "Contraseña", true);
    }

    private static void SetPlaceholder(TextBox textBox, string placeholder, bool isPassword = false)
    {
        textBox.ForeColor = Color.FromArgb(120, 128, 145);
        textBox.Text = placeholder;
        textBox.Tag = new PlaceholderState(placeholder, isPassword);

        textBox.Enter += TextBox_Enter;
        textBox.Leave += TextBox_Leave;
    }

    private static void TextBox_Enter(object? sender, EventArgs e)
    {
        if (sender is not TextBox textBox || textBox.Tag is not PlaceholderState state) return;
        if (textBox.Text != state.Placeholder) return;

        textBox.Text = "";
        textBox.ForeColor = Color.FromArgb(28, 33, 43);
        textBox.UseSystemPasswordChar = state.IsPassword;
    }

    private static void TextBox_Leave(object? sender, EventArgs e)
    {
        if (sender is not TextBox textBox || textBox.Tag is not PlaceholderState state) return;
        if (!string.IsNullOrWhiteSpace(textBox.Text)) return;

        textBox.UseSystemPasswordChar = false;
        textBox.ForeColor = Color.FromArgb(120, 128, 145);
        textBox.Text = state.Placeholder;
    }

    private void btnConexion_Click(object? sender, EventArgs e)
    {
        using var f = new FormConexionDB();
        if (f.ShowDialog(this) == DialogResult.OK)
            txtUsuario.Focus();
    }

    private void btnIngresar_Click(object? sender, EventArgs e)
    {
        var username = ObtenerValorReal(txtUsuario);
        var password = ObtenerValorReal(txtPassword);

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Ingrese usuario y contraseña.", "Login",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            var usuario = _authService.Autenticar(username, password);

            if (usuario is null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetPlaceholder(txtPassword);
                txtPassword.Focus();
                return;
            }

            SesionActual.Usuario = usuario;
            Hide();
            using var principal = new FormPrincipal();
            principal.ShowDialog();
            SesionActual.CerrarSesion();
            ResetPlaceholder(txtUsuario);
            ResetPlaceholder(txtPassword);
            txtUsuario.Focus();
            Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al conectar con la base de datos:\n\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnRegistrarme_Click(object? sender, EventArgs e)
    {
        using var f = new FormRegistroPaciente();
        if (f.ShowDialog(this) == DialogResult.OK)
            txtUsuario.Focus();
    }

    private static string ObtenerValorReal(TextBox textBox)
    {
        if (textBox.Tag is not PlaceholderState state) return textBox.Text.Trim();
        return textBox.Text == state.Placeholder ? string.Empty : textBox.Text.Trim();
    }

    private static void ResetPlaceholder(TextBox textBox)
    {
        if (textBox.Tag is not PlaceholderState state) return;
        textBox.UseSystemPasswordChar = false;
        textBox.ForeColor = Color.FromArgb(120, 128, 145);
        textBox.Text = state.Placeholder;
    }

    private sealed class PlaceholderState(string placeholder, bool isPassword)
    {
        public string Placeholder { get; } = placeholder;
        public bool IsPassword { get; } = isPassword;
    }
}
