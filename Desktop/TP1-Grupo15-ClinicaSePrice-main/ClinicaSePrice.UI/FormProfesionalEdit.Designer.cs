#nullable enable
namespace ClinicaSePrice.UI;

partial class FormProfesionalEdit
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
    private Label    lblEspecialidad = null!;
    private ComboBox cmbEspecialidad = null!;
    private Label    lblMatricula  = null!;
    private TextBox  txtMatricula  = null!;
    private Label    lblActivo     = null!;
    private CheckBox chkActivo     = null!;
    private Button   btnGuardar    = null!;
    private Button   btnCancelar   = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblDni          = new Label();
        txtDni          = new TextBox();
        lblNombre       = new Label();
        txtNombre       = new TextBox();
        lblApellido     = new Label();
        txtApellido     = new TextBox();
        lblTelefono     = new Label();
        txtTelefono     = new TextBox();
        lblEmail        = new Label();
        txtEmail        = new TextBox();
        lblFechaNac     = new Label();
        chkFechaNac     = new CheckBox();
        dtpFechaNac     = new DateTimePicker();
        lblEspecialidad = new Label();
        cmbEspecialidad = new ComboBox();
        lblMatricula    = new Label();
        txtMatricula    = new TextBox();
        lblActivo       = new Label();
        chkActivo       = new CheckBox();
        btnGuardar      = new Button();
        btnCancelar     = new Button();
        SuspendLayout();

        const int labelX = 25;
        const int inputX = 150;
        const int inputW = 280;
        var y = 25;
        const int rowH = 35;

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

        PutLabel(lblDni,        "DNI:");          PutInput(txtDni);
        PutLabel(lblNombre,     "Nombre:");       PutInput(txtNombre);
        PutLabel(lblApellido,   "Apellido:");     PutInput(txtApellido);
        PutLabel(lblTelefono,   "Teléfono:");     PutInput(txtTelefono);
        PutLabel(lblEmail,      "Email:");        PutInput(txtEmail);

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

        PutLabel(lblEspecialidad, "Especialidad:");
        cmbEspecialidad.Location = new Point(inputX, y);
        cmbEspecialidad.Size     = new Size(inputW, 23);
        cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
        y += rowH;

        PutLabel(lblMatricula, "Matrícula:");     PutInput(txtMatricula);

        PutLabel(lblActivo, "Activo:");
        chkActivo.Location = new Point(inputX, y + 2);
        chkActivo.Size     = new Size(20, 20);
        chkActivo.Checked  = true;
        chkActivo.UseVisualStyleBackColor = true;
        y += rowH;

        y += 15;
        btnGuardar.Location = new Point(inputX, y);
        btnGuardar.Size     = new Size(130, 35);
        btnGuardar.Text     = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCancelar.Location = new Point(inputX + 150, y);
        btnCancelar.Size     = new Size(130, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;
        y += 50;

        AcceptButton        = btnGuardar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(460, y);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Profesional";

        Controls.Add(lblDni);          Controls.Add(txtDni);
        Controls.Add(lblNombre);       Controls.Add(txtNombre);
        Controls.Add(lblApellido);     Controls.Add(txtApellido);
        Controls.Add(lblTelefono);     Controls.Add(txtTelefono);
        Controls.Add(lblEmail);        Controls.Add(txtEmail);
        Controls.Add(lblFechaNac);     Controls.Add(chkFechaNac);  Controls.Add(dtpFechaNac);
        Controls.Add(lblEspecialidad); Controls.Add(cmbEspecialidad);
        Controls.Add(lblMatricula);    Controls.Add(txtMatricula);
        Controls.Add(lblActivo);       Controls.Add(chkActivo);
        Controls.Add(btnGuardar);      Controls.Add(btnCancelar);

        Load += FormProfesionalEdit_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
