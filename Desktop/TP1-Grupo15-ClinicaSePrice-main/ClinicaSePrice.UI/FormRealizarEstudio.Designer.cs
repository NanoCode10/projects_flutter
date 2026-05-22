#nullable enable
namespace ClinicaSePrice.UI;

partial class FormRealizarEstudio
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblPaciente      = null!;
    private Label    lblTipo          = null!;
    private ComboBox cmbTipo          = null!;
    private Label    lblTipoInfo      = null!;
    private Label    lblInsumos       = null!;
    private DataGridView grid         = null!;
    private Label    lblObservaciones = null!;
    private TextBox  txtObservaciones = null!;
    private Button   btnRegistrar     = null!;
    private Button   btnCancelar      = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblPaciente      = new Label();
        lblTipo          = new Label();
        cmbTipo          = new ComboBox();
        lblTipoInfo      = new Label();
        lblInsumos       = new Label();
        grid             = new DataGridView();
        lblObservaciones = new Label();
        txtObservaciones = new TextBox();
        btnRegistrar     = new Button();
        btnCancelar      = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblPaciente.Location = new Point(15, 15);
        lblPaciente.Size     = new Size(640, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "Paciente:";

        lblTipo.Location = new Point(15, 48);
        lblTipo.Size     = new Size(95, 23);
        lblTipo.Text     = "Tipo de estudio:";

        cmbTipo.Location = new Point(115, 45);
        cmbTipo.Size     = new Size(300, 23);
        cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;

        lblTipoInfo.Location  = new Point(15, 75);
        lblTipoInfo.Size      = new Size(640, 23);
        lblTipoInfo.ForeColor = Color.DarkSlateBlue;
        lblTipoInfo.Text      = "";

        lblInsumos.Location = new Point(15, 105);
        lblInsumos.Size     = new Size(400, 23);
        lblInsumos.Text     = "Insumos consumidos (poné la cantidad usada):";

        grid.Location              = new Point(15, 130);
        grid.Size                  = new Size(640, 230);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect           = false;
        grid.RowHeadersVisible     = false;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EditMode              = DataGridViewEditMode.EditOnEnter;

        lblObservaciones.Location = new Point(15, 370);
        lblObservaciones.Size     = new Size(110, 23);
        lblObservaciones.Text     = "Observaciones:";

        txtObservaciones.Location  = new Point(130, 370);
        txtObservaciones.Size      = new Size(525, 55);
        txtObservaciones.Multiline = true;

        btnRegistrar.Location = new Point(385, 440);
        btnRegistrar.Size     = new Size(160, 38);
        btnRegistrar.Text     = "Registrar estudio";
        btnRegistrar.UseVisualStyleBackColor = true;
        btnRegistrar.Click   += btnRegistrar_Click;

        btnCancelar.Location = new Point(555, 440);
        btnCancelar.Size     = new Size(100, 38);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;

        AcceptButton        = btnRegistrar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(675, 495);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Atención de estudio (CU-B-003)";
        Controls.Add(lblPaciente);
        Controls.Add(lblTipo);
        Controls.Add(cmbTipo);
        Controls.Add(lblTipoInfo);
        Controls.Add(lblInsumos);
        Controls.Add(grid);
        Controls.Add(lblObservaciones);
        Controls.Add(txtObservaciones);
        Controls.Add(btnRegistrar);
        Controls.Add(btnCancelar);
        Load += FormRealizarEstudio_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
