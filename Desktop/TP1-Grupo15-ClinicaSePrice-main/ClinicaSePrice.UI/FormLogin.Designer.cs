#nullable enable
namespace ClinicaSePrice.UI;

partial class FormLogin
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlSuperior = null!;
    private LinkLabel lnkConexion = null!;
    private Panel pnlVisual = null!;
    private PictureBox picVisual = null!;
    private Label lblVisualTitulo = null!;
    private Label lblVisualSubtitulo = null!;
    private Panel pnlFormulario = null!;
    private Label lblTitulo = null!;
    private Label lblSubtitulo = null!;
    private TextBox txtUsuario = null!;
    private TextBox txtPassword = null!;
    private Button btnIngresar = null!;
    private Label lblNoCuenta = null!;
    private LinkLabel lnkRegistrarme = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlSuperior = new Panel();
        lnkConexion = new LinkLabel();
        pnlVisual = new Panel();
        picVisual = new PictureBox();
        lblVisualTitulo = new Label();
        lblVisualSubtitulo = new Label();
        pnlFormulario = new Panel();
        lblTitulo = new Label();
        lblSubtitulo = new Label();
        txtUsuario = new TextBox();
        txtPassword = new TextBox();
        btnIngresar = new Button();
        lblNoCuenta = new Label();
        lnkRegistrarme = new LinkLabel();
        pnlSuperior.SuspendLayout();
        pnlVisual.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picVisual).BeginInit();
        pnlFormulario.SuspendLayout();
        SuspendLayout();

        // pnlSuperior
        pnlSuperior.BackColor = Color.FromArgb(245, 247, 250);
        pnlSuperior.Controls.Add(lnkConexion);
        pnlSuperior.Dock = DockStyle.Top;
        pnlSuperior.Location = new Point(0, 0);
        pnlSuperior.Name = "pnlSuperior";
        pnlSuperior.Size = new Size(860, 28);

        // lnkConexion
        lnkConexion.ActiveLinkColor = Color.FromArgb(37, 99, 235);
        lnkConexion.AutoSize = true;
        lnkConexion.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkConexion.LinkColor = Color.FromArgb(60, 69, 89);
        lnkConexion.Location = new Point(786, 6);
        lnkConexion.Name = "lnkConexion";
        lnkConexion.Size = new Size(56, 15);
        lnkConexion.TabStop = true;
        lnkConexion.Text = "Conexión";
        lnkConexion.VisitedLinkColor = Color.FromArgb(60, 69, 89);
        lnkConexion.Click += btnConexion_Click;

        // pnlVisual
        pnlVisual.BackColor = Color.FromArgb(238, 238, 238);
        pnlVisual.Controls.Add(picVisual);
        pnlVisual.Controls.Add(lblVisualTitulo);
        pnlVisual.Controls.Add(lblVisualSubtitulo);
        pnlVisual.Location = new Point(0, 28);
        pnlVisual.Name = "pnlVisual";
        pnlVisual.Size = new Size(390, 500);

        // picVisual
        picVisual.Location = new Point(24, 26);
        picVisual.Name = "picVisual";
        picVisual.Size = new Size(342, 324);
        picVisual.SizeMode = PictureBoxSizeMode.Zoom;
        picVisual.TabStop = false;

        // lblVisualTitulo
        lblVisualTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblVisualTitulo.ForeColor = Color.FromArgb(47, 92, 214);
        lblVisualTitulo.Location = new Point(24, 366);
        lblVisualTitulo.Name = "lblVisualTitulo";
        lblVisualTitulo.Size = new Size(342, 34);
        lblVisualTitulo.Text = "Clínica SePrice";
        lblVisualTitulo.TextAlign = ContentAlignment.MiddleCenter;

        // lblVisualSubtitulo
        lblVisualSubtitulo.Font = new Font("Segoe UI", 10F);
        lblVisualSubtitulo.ForeColor = Color.FromArgb(102, 110, 125);
        lblVisualSubtitulo.Location = new Point(42, 405);
        lblVisualSubtitulo.Name = "lblVisualSubtitulo";
        lblVisualSubtitulo.Size = new Size(306, 42);
        lblVisualSubtitulo.Text = "Cuidamos cada consulta con una gestión simple, clara y cercana.";
        lblVisualSubtitulo.TextAlign = ContentAlignment.TopCenter;

        // pnlFormulario
        pnlFormulario.BackColor = Color.FromArgb(238, 238, 238);
        pnlFormulario.Controls.Add(lblTitulo);
        pnlFormulario.Controls.Add(lblSubtitulo);
        pnlFormulario.Controls.Add(txtUsuario);
        pnlFormulario.Controls.Add(txtPassword);
        pnlFormulario.Controls.Add(btnIngresar);
        pnlFormulario.Controls.Add(lblNoCuenta);
        pnlFormulario.Controls.Add(lnkRegistrarme);
        pnlFormulario.Location = new Point(390, 28);
        pnlFormulario.Name = "pnlFormulario";
        pnlFormulario.Size = new Size(470, 500);

        // lblTitulo
        lblTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.FromArgb(28, 33, 43);
        lblTitulo.Location = new Point(78, 94);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(250, 46);
        lblTitulo.Text = "Iniciar sesión";

        // lblSubtitulo
        lblSubtitulo.Font = new Font("Segoe UI", 10F);
        lblSubtitulo.ForeColor = Color.FromArgb(112, 118, 132);
        lblSubtitulo.Location = new Point(78, 146);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(320, 40);
        lblSubtitulo.Text = "Ingresá tus credenciales para acceder al sistema.";

        // txtUsuario
        txtUsuario.BorderStyle = BorderStyle.FixedSingle;
        txtUsuario.Font = new Font("Segoe UI", 11F);
        txtUsuario.Location = new Point(78, 208);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(320, 27);

        // txtPassword
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.Location = new Point(78, 263);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(320, 27);

        // btnIngresar
        btnIngresar.BackColor = Color.FromArgb(47, 92, 214);
        btnIngresar.FlatAppearance.BorderSize = 0;
        btnIngresar.FlatStyle = FlatStyle.Flat;
        btnIngresar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnIngresar.ForeColor = Color.White;
        btnIngresar.Location = new Point(78, 324);
        btnIngresar.Name = "btnIngresar";
        btnIngresar.Size = new Size(320, 42);
        btnIngresar.Text = "Ingresar";
        btnIngresar.UseVisualStyleBackColor = false;
        btnIngresar.Click += btnIngresar_Click;

        // lblNoCuenta
        lblNoCuenta.Font = new Font("Segoe UI", 10F);
        lblNoCuenta.ForeColor = Color.FromArgb(112, 118, 132);
        lblNoCuenta.Location = new Point(66, 388);
        lblNoCuenta.Name = "lblNoCuenta";
        lblNoCuenta.Size = new Size(135, 20);
        lblNoCuenta.Text = "¿No tenés usuario?";

        // lnkRegistrarme
        lnkRegistrarme.ActiveLinkColor = Color.FromArgb(33, 73, 180);
        lnkRegistrarme.AutoSize = false;
        lnkRegistrarme.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lnkRegistrarme.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkRegistrarme.LinkColor = Color.FromArgb(47, 92, 214);
        lnkRegistrarme.Location = new Point(205, 388);
        lnkRegistrarme.Name = "lnkRegistrarme";
        lnkRegistrarme.Size = new Size(150, 20);
        lnkRegistrarme.TabStop = true;
        lnkRegistrarme.Text = "Registrar paciente";
        lnkRegistrarme.TextAlign = ContentAlignment.MiddleLeft;
        lnkRegistrarme.VisitedLinkColor = Color.FromArgb(47, 92, 214);
        lnkRegistrarme.Click += btnRegistrarme_Click;

        // FormLogin
        AcceptButton = btnIngresar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(238, 238, 238);
        ClientSize = new Size(860, 528);
        Controls.Add(pnlFormulario);
        Controls.Add(pnlVisual);
        Controls.Add(pnlSuperior);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Iniciar sesión - Clínica SePrice";
        pnlSuperior.ResumeLayout(false);
        pnlSuperior.PerformLayout();
        pnlVisual.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picVisual).EndInit();
        pnlFormulario.ResumeLayout(false);
        pnlFormulario.PerformLayout();
        ResumeLayout(false);
    }
}
