#nullable enable
namespace ClinicaSePrice.UI;

partial class FormRegistroPaciente
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblDni        = null!;
    private TextBox  txtDni        = null!;
    private Label    lblNombre     = null!;
    private TextBox  txtNombre     = null!;
    private Label    lblApellido   = null!;
    private TextBox  txtApellido   = null!;
    private Label    lblTelefono   = null!;
    private TextBox  txtTelefono   = null!;
    private Label    lblEmail      = null!;
    private TextBox  txtEmail      = null!;
    private Label    lblFechaNac   = null!;
    private CheckBox chkFechaNac   = null!;
    private DateTimePicker dtpFechaNac = null!;
    private Label    lblObraSocial = null!;
    private ComboBox cmbObraSocial = null!;
    private Label    lblAfiliado   = null!;
    private TextBox  txtAfiliado   = null!;
    private Label    lblCuenta     = null!;
    private Label    lblUsuario    = null!;
    private TextBox  txtUsuario    = null!;
    private Label    lblPassword   = null!;
    private TextBox  txtPassword   = null!;
    private Label    lblPassword2  = null!;
    private TextBox  txtPassword2  = null!;
    private Button   btnRegistrar  = null!;
    private Button   btnCancelar   = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblDni        = new Label();
        txtDni        = new TextBox();
        lblNombre     = new Label();
        txtNombre     = new TextBox();
        lblApellido   = new Label();
        txtApellido   = new TextBox();
        lblTelefono   = new Label();
        txtTelefono   = new TextBox();
        lblEmail      = new Label();
        txtEmail      = new TextBox();
        lblFechaNac   = new Label();
        chkFechaNac   = new CheckBox();
        dtpFechaNac   = new DateTimePicker();
        lblObraSocial = new Label();
        cmbObraSocial = new ComboBox();
        lblAfiliado   = new Label();
        txtAfiliado   = new TextBox();
        lblCuenta     = new Label();
        lblUsuario    = new Label();
        txtUsuario    = new TextBox();
        lblPassword   = new Label();
        txtPassword   = new TextBox();
        lblPassword2  = new Label();
        txtPassword2  = new TextBox();
        btnRegistrar  = new Button();
        btnCancelar   = new Button();
        SuspendLayout();

        const int labelX = 25;
        const int inputX = 150;
        const int inputW = 280;
        var y = 20;
        const int rowH = 33;

        void PutLabel(Label l, string text)
        {
            l.Location = new Point(labelX, y + 4);
            l.Size     = new Size(120, 23);
            l.Text     = text;
        }
        void PutInput(Control c)
        {
            c.Location = new Point(inputX, y);
            c.Size     = new Size(inputW, 23);
            y += rowH;
        }

        PutLabel(lblDni,      "DNI:");        PutInput(txtDni);
        PutLabel(lblNombre,   "Nombre:");     PutInput(txtNombre);
        PutLabel(lblApellido, "Apellido:");   PutInput(txtApellido);
        PutLabel(lblTelefono, "Teléfono:");   PutInput(txtTelefono);
        PutLabel(lblEmail,    "Email:");      PutInput(txtEmail);

        PutLabel(lblFechaNac, "Fecha de nac.:");
        chkFechaNac.Location = new Point(inputX, y + 3);
        chkFechaNac.Size     = new Size(20, 20);
        chkFechaNac.UseVisualStyleBackColor = true;
        chkFechaNac.CheckedChanged += chkFechaNac_CheckedChanged;
        dtpFechaNac.Location = new Point(inputX + 25, y);
        dtpFechaNac.Size     = new Size(inputW - 25, 23);
        dtpFechaNac.Format   = DateTimePickerFormat.Short;
        dtpFechaNac.Enabled  = false;
        y += rowH;

        PutLabel(lblObraSocial, "Obra social:");
        cmbObraSocial.Location = new Point(inputX, y);
        cmbObraSocial.Size     = new Size(inputW, 23);
        cmbObraSocial.DropDownStyle = ComboBoxStyle.DropDownList;
        y += rowH;

        PutLabel(lblAfiliado, "N° afiliado:");   PutInput(txtAfiliado);

        y += 8;
        lblCuenta.Location = new Point(labelX, y);
        lblCuenta.Size     = new Size(380, 23);
        lblCuenta.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCuenta.Text     = "Datos de la cuenta";
        y += 28;

        PutLabel(lblUsuario,   "Usuario:");      PutInput(txtUsuario);
        PutLabel(lblPassword,  "Contraseña:");
        txtPassword.Location = new Point(inputX, y);
        txtPassword.Size     = new Size(inputW, 23);
        txtPassword.UseSystemPasswordChar = true;
        y += rowH;
        PutLabel(lblPassword2, "Repetir contraseña:");
        txtPassword2.Location = new Point(inputX, y);
        txtPassword2.Size     = new Size(inputW, 23);
        txtPassword2.UseSystemPasswordChar = true;
        y += rowH;

        y += 12;
        btnRegistrar.Location = new Point(inputX, y);
        btnRegistrar.Size     = new Size(135, 35);
        btnRegistrar.Text     = "Registrarme";
        btnRegistrar.UseVisualStyleBackColor = true;
        btnRegistrar.Click   += btnRegistrar_Click;

        btnCancelar.Location = new Point(inputX + 145, y);
        btnCancelar.Size     = new Size(135, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;
        y += 50;

        AcceptButton        = btnRegistrar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(460, y);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Registro de paciente";
        Controls.Add(lblDni);        Controls.Add(txtDni);
        Controls.Add(lblNombre);     Controls.Add(txtNombre);
        Controls.Add(lblApellido);   Controls.Add(txtApellido);
        Controls.Add(lblTelefono);   Controls.Add(txtTelefono);
        Controls.Add(lblEmail);      Controls.Add(txtEmail);
        Controls.Add(lblFechaNac);   Controls.Add(chkFechaNac);  Controls.Add(dtpFechaNac);
        Controls.Add(lblObraSocial); Controls.Add(cmbObraSocial);
        Controls.Add(lblAfiliado);   Controls.Add(txtAfiliado);
        Controls.Add(lblCuenta);
        Controls.Add(lblUsuario);    Controls.Add(txtUsuario);
        Controls.Add(lblPassword);   Controls.Add(txtPassword);
        Controls.Add(lblPassword2);  Controls.Add(txtPassword2);
        Controls.Add(btnRegistrar);  Controls.Add(btnCancelar);
        Load += FormRegistroPaciente_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
