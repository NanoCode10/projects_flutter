#nullable enable
namespace ClinicaSePrice.UI;

partial class FormSolicitarEstudio
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblProfesional  = null!;
    private GroupBox grpPaciente     = null!;
    private Label    lblDni          = null!;
    private TextBox  txtDni          = null!;
    private Button   btnBuscar       = null!;
    private Button   btnRegistrar    = null!;
    private Label    lblPaciente     = null!;
    private Label    lblTipoEstudio  = null!;
    private ComboBox cmbTipoEstudio  = null!;
    private Label    lblInfo         = null!;
    private Label    lblSectorOrigen = null!;
    private ComboBox cmbSectorOrigen = null!;
    private Label    lblUbicacion    = null!;
    private TextBox  txtUbicacion    = null!;
    private Label    lblPreparacion  = null!;
    private TextBox  txtPreparacion  = null!;
    private Button   btnGenerar      = null!;
    private Button   btnCerrar       = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblProfesional  = new Label();
        grpPaciente     = new GroupBox();
        lblDni          = new Label();
        txtDni          = new TextBox();
        btnBuscar       = new Button();
        btnRegistrar    = new Button();
        lblPaciente     = new Label();
        lblTipoEstudio  = new Label();
        cmbTipoEstudio  = new ComboBox();
        lblInfo         = new Label();
        lblSectorOrigen = new Label();
        cmbSectorOrigen = new ComboBox();
        lblUbicacion    = new Label();
        txtUbicacion    = new TextBox();
        lblPreparacion  = new Label();
        txtPreparacion  = new TextBox();
        btnGenerar      = new Button();
        btnCerrar       = new Button();
        grpPaciente.SuspendLayout();
        SuspendLayout();

        lblProfesional.Location = new Point(15, 12);
        lblProfesional.Size     = new Size(630, 23);
        lblProfesional.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProfesional.Text     = "Solicitante:";

        grpPaciente.Location = new Point(15, 40);
        grpPaciente.Size     = new Size(630, 90);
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

        btnRegistrar.Location = new Point(495, 26);
        btnRegistrar.Size     = new Size(120, 26);
        btnRegistrar.Text     = "Registrar nuevo";
        btnRegistrar.UseVisualStyleBackColor = true;
        btnRegistrar.Click   += btnRegistrar_Click;

        lblPaciente.Location = new Point(15, 58);
        lblPaciente.Size     = new Size(600, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "(sin paciente seleccionado)";

        grpPaciente.Controls.Add(lblDni);
        grpPaciente.Controls.Add(txtDni);
        grpPaciente.Controls.Add(btnBuscar);
        grpPaciente.Controls.Add(btnRegistrar);
        grpPaciente.Controls.Add(lblPaciente);

        lblTipoEstudio.Location = new Point(15, 145);
        lblTipoEstudio.Size     = new Size(95, 23);
        lblTipoEstudio.Text     = "Tipo de estudio:";

        cmbTipoEstudio.Location = new Point(130, 142);
        cmbTipoEstudio.Size     = new Size(280, 23);
        cmbTipoEstudio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoEstudio.SelectedIndexChanged += cmbTipoEstudio_SelectedIndexChanged;

        lblInfo.Location  = new Point(15, 170);
        lblInfo.Size      = new Size(630, 23);
        lblInfo.ForeColor = Color.DarkSlateBlue;
        lblInfo.Text      = "";

        lblSectorOrigen.Location = new Point(15, 203);
        lblSectorOrigen.Size     = new Size(110, 23);
        lblSectorOrigen.Text     = "Sector de origen:";

        cmbSectorOrigen.Location = new Point(130, 200);
        cmbSectorOrigen.Size     = new Size(180, 23);
        cmbSectorOrigen.DropDownStyle = ComboBoxStyle.DropDownList;

        lblUbicacion.Location = new Point(15, 233);
        lblUbicacion.Size     = new Size(110, 23);
        lblUbicacion.Text     = "Ubicación:";

        txtUbicacion.Location = new Point(130, 230);
        txtUbicacion.Size     = new Size(280, 23);

        lblPreparacion.Location = new Point(15, 263);
        lblPreparacion.Size     = new Size(110, 23);
        lblPreparacion.Text     = "Preparación:";

        txtPreparacion.Location  = new Point(130, 260);
        txtPreparacion.Size      = new Size(500, 55);
        txtPreparacion.Multiline = true;

        btnGenerar.Location = new Point(360, 335);
        btnGenerar.Size     = new Size(160, 38);
        btnGenerar.Text     = "Generar orden";
        btnGenerar.UseVisualStyleBackColor = true;
        btnGenerar.Click   += btnGenerar_Click;

        btnCerrar.Location = new Point(530, 335);
        btnCerrar.Size     = new Size(100, 38);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(660, 390);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Solicitar estudio guardia / internación (CU-B-002B)";
        Controls.Add(lblProfesional);
        Controls.Add(grpPaciente);
        Controls.Add(lblTipoEstudio);
        Controls.Add(cmbTipoEstudio);
        Controls.Add(lblInfo);
        Controls.Add(lblSectorOrigen);
        Controls.Add(cmbSectorOrigen);
        Controls.Add(lblUbicacion);
        Controls.Add(txtUbicacion);
        Controls.Add(lblPreparacion);
        Controls.Add(txtPreparacion);
        Controls.Add(btnGenerar);
        Controls.Add(btnCerrar);
        Load += FormSolicitarEstudio_Load;
        grpPaciente.ResumeLayout(false);
        grpPaciente.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
