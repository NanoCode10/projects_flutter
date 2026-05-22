#nullable enable
namespace ClinicaSePrice.UI;

partial class FormLaboratorioSinTurno
{
    private System.ComponentModel.IContainer? components = null;
    private GroupBox grpPaciente   = null!;
    private Label    lblDni        = null!;
    private TextBox  txtDni        = null!;
    private Button   btnBuscar     = null!;
    private Button   btnRegistrar  = null!;
    private Label    lblPaciente   = null!;
    private Label    lblTipoEstudio= null!;
    private ComboBox cmbTipoEstudio= null!;
    private Label    lblInfo       = null!;
    private Button   btnIngresar   = null!;
    private Button   btnCerrar     = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpPaciente    = new GroupBox();
        lblDni         = new Label();
        txtDni         = new TextBox();
        btnBuscar      = new Button();
        btnRegistrar   = new Button();
        lblPaciente    = new Label();
        lblTipoEstudio = new Label();
        cmbTipoEstudio = new ComboBox();
        lblInfo        = new Label();
        btnIngresar    = new Button();
        btnCerrar      = new Button();
        grpPaciente.SuspendLayout();
        SuspendLayout();

        grpPaciente.Location = new Point(15, 15);
        grpPaciente.Size     = new Size(620, 90);
        grpPaciente.Text     = "Paciente";

        lblDni.Location = new Point(15, 30);
        lblDni.Size     = new Size(35, 23);
        lblDni.Text     = "DNI:";

        txtDni.Location = new Point(55, 27);
        txtDni.Size     = new Size(140, 23);
        txtDni.KeyDown += txtDni_KeyDown;

        btnBuscar.Location = new Point(205, 26);
        btnBuscar.Size     = new Size(90, 26);
        btnBuscar.Text     = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click   += btnBuscar_Click;

        btnRegistrar.Location = new Point(485, 26);
        btnRegistrar.Size     = new Size(120, 26);
        btnRegistrar.Text     = "Registrar nuevo";
        btnRegistrar.UseVisualStyleBackColor = true;
        btnRegistrar.Click   += btnRegistrar_Click;

        lblPaciente.Location = new Point(15, 58);
        lblPaciente.Size     = new Size(590, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "(sin paciente seleccionado)";

        grpPaciente.Controls.Add(lblDni);
        grpPaciente.Controls.Add(txtDni);
        grpPaciente.Controls.Add(btnBuscar);
        grpPaciente.Controls.Add(btnRegistrar);
        grpPaciente.Controls.Add(lblPaciente);

        lblTipoEstudio.Location = new Point(15, 125);
        lblTipoEstudio.Size     = new Size(95, 23);
        lblTipoEstudio.Text     = "Tipo de estudio:";

        cmbTipoEstudio.Location = new Point(115, 122);
        cmbTipoEstudio.Size     = new Size(300, 23);
        cmbTipoEstudio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoEstudio.SelectedIndexChanged += cmbTipoEstudio_SelectedIndexChanged;

        lblInfo.Location  = new Point(15, 155);
        lblInfo.Size      = new Size(620, 23);
        lblInfo.ForeColor = Color.DarkSlateBlue;
        lblInfo.Text      = "";

        btnIngresar.Location = new Point(365, 200);
        btnIngresar.Size     = new Size(160, 38);
        btnIngresar.Text     = "Ingresar a la cola";
        btnIngresar.UseVisualStyleBackColor = true;
        btnIngresar.Click   += btnIngresar_Click;

        btnCerrar.Location = new Point(535, 200);
        btnCerrar.Size     = new Size(100, 38);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(650, 255);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Laboratorio sin turno (CU-B-002A)";
        Controls.Add(grpPaciente);
        Controls.Add(lblTipoEstudio);
        Controls.Add(cmbTipoEstudio);
        Controls.Add(lblInfo);
        Controls.Add(btnIngresar);
        Controls.Add(btnCerrar);
        Load += FormLaboratorioSinTurno_Load;
        grpPaciente.ResumeLayout(false);
        grpPaciente.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
