#nullable enable
namespace ClinicaSePrice.UI;

partial class FormConexionDB
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblServidor = null!;
    private Label lblBaseDatos = null!;
    private Label lblUsuario = null!;
    private Label lblPassword = null!;
    private Label lblPuerto = null!;
    private TextBox txtServidor = null!;
    private TextBox txtBaseDatos = null!;
    private TextBox txtUsuario = null!;
    private TextBox txtPassword = null!;
    private NumericUpDown nudPuerto = null!;
    private Button btnTest = null!;
    private Button btnAceptar = null!;
    private Button btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblServidor = new Label();
        lblBaseDatos = new Label();
        lblUsuario = new Label();
        lblPassword = new Label();
        lblPuerto = new Label();
        txtServidor = new TextBox();
        txtBaseDatos = new TextBox();
        txtUsuario = new TextBox();
        txtPassword = new TextBox();
        nudPuerto = new NumericUpDown();
        btnTest = new Button();
        btnAceptar = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)nudPuerto).BeginInit();
        SuspendLayout();

        lblServidor.Location = new Point(20, 20);
        lblServidor.Size = new Size(90, 23);
        lblServidor.Text = "Servidor:";

        txtServidor.Location = new Point(120, 17);
        txtServidor.Size = new Size(220, 23);

        lblBaseDatos.Location = new Point(20, 55);
        lblBaseDatos.Size = new Size(90, 23);
        lblBaseDatos.Text = "Base de datos:";

        txtBaseDatos.Location = new Point(120, 52);
        txtBaseDatos.Size = new Size(220, 23);

        lblUsuario.Location = new Point(20, 90);
        lblUsuario.Size = new Size(90, 23);
        lblUsuario.Text = "Usuario:";

        txtUsuario.Location = new Point(120, 87);
        txtUsuario.Size = new Size(220, 23);

        lblPassword.Location = new Point(20, 125);
        lblPassword.Size = new Size(90, 23);
        lblPassword.Text = "Contraseña:";

        txtPassword.Location = new Point(120, 122);
        txtPassword.Size = new Size(220, 23);
        txtPassword.UseSystemPasswordChar = true;

        lblPuerto.Location = new Point(20, 160);
        lblPuerto.Size = new Size(90, 23);
        lblPuerto.Text = "Puerto:";

        nudPuerto.Location = new Point(120, 157);
        nudPuerto.Maximum = 65535;
        nudPuerto.Minimum = 1;
        nudPuerto.Size = new Size(100, 23);
        nudPuerto.Value = 3306;

        btnTest.Location = new Point(20, 205);
        btnTest.Size = new Size(90, 32);
        btnTest.Text = "Test";
        btnTest.UseVisualStyleBackColor = true;
        btnTest.Click += btnTest_Click;

        btnAceptar.Location = new Point(154, 205);
        btnAceptar.Size = new Size(90, 32);
        btnAceptar.Text = "Aceptar";
        btnAceptar.UseVisualStyleBackColor = true;
        btnAceptar.Click += btnAceptar_Click;

        btnCancelar.Location = new Point(250, 205);
        btnCancelar.Size = new Size(90, 32);
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click += btnCancelar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(364, 256);
        Controls.Add(lblServidor);
        Controls.Add(txtServidor);
        Controls.Add(lblBaseDatos);
        Controls.Add(txtBaseDatos);
        Controls.Add(lblUsuario);
        Controls.Add(txtUsuario);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPuerto);
        Controls.Add(nudPuerto);
        Controls.Add(btnTest);
        Controls.Add(btnAceptar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Configuración de conexión";
        Load += FormConexionDB_Load;
        ((System.ComponentModel.ISupportInitialize)nudPuerto).EndInit();
        ResumeLayout(false);
    }
}
