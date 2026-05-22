#nullable enable
namespace ClinicaSePrice.UI;

partial class FormAcreditarTurno
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblDni       = null!;
    private TextBox  txtDni       = null!;
    private Button   btnBuscar    = null!;
    private Label    lblPaciente  = null!;
    private Label    lblTurnos    = null!;
    private DataGridView grid     = null!;
    private GroupBox grpModalidad = null!;
    private RadioButton rbObraSocial = null!;
    private RadioButton rbParticular = null!;
    private Button   btnAcreditar = null!;
    private Button   btnCerrar    = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblDni       = new Label();
        txtDni       = new TextBox();
        btnBuscar    = new Button();
        lblPaciente  = new Label();
        lblTurnos    = new Label();
        grid         = new DataGridView();
        grpModalidad = new GroupBox();
        rbObraSocial = new RadioButton();
        rbParticular = new RadioButton();
        btnAcreditar = new Button();
        btnCerrar    = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        grpModalidad.SuspendLayout();
        SuspendLayout();

        lblDni.Location = new Point(15, 20);
        lblDni.Size     = new Size(35, 23);
        lblDni.Text     = "DNI:";

        txtDni.Location = new Point(55, 17);
        txtDni.Size     = new Size(150, 23);
        txtDni.KeyDown += txtDni_KeyDown;

        btnBuscar.Location = new Point(215, 16);
        btnBuscar.Size     = new Size(90, 26);
        btnBuscar.Text     = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click   += btnBuscar_Click;

        lblPaciente.Location = new Point(15, 50);
        lblPaciente.Size     = new Size(620, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "(sin paciente)";

        lblTurnos.Location = new Point(15, 78);
        lblTurnos.Size     = new Size(620, 20);
        lblTurnos.Text     = "";

        grid.Location              = new Point(15, 102);
        grid.Size                  = new Size(620, 230);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;

        grpModalidad.Location = new Point(15, 345);
        grpModalidad.Size     = new Size(300, 60);
        grpModalidad.Text     = "Modalidad de pago";

        rbObraSocial.Location = new Point(20, 25);
        rbObraSocial.Size     = new Size(110, 24);
        rbObraSocial.Text     = "Obra social";
        rbObraSocial.UseVisualStyleBackColor = true;

        rbParticular.Location = new Point(150, 25);
        rbParticular.Size     = new Size(110, 24);
        rbParticular.Text     = "Particular";
        rbParticular.Checked  = true;
        rbParticular.UseVisualStyleBackColor = true;

        grpModalidad.Controls.Add(rbObraSocial);
        grpModalidad.Controls.Add(rbParticular);

        btnAcreditar.Location = new Point(380, 355);
        btnAcreditar.Size     = new Size(140, 38);
        btnAcreditar.Text     = "Acreditar";
        btnAcreditar.UseVisualStyleBackColor = true;
        btnAcreditar.Click   += btnAcreditar_Click;

        btnCerrar.Location = new Point(530, 355);
        btnCerrar.Size     = new Size(105, 38);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AcceptButton        = btnBuscar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(650, 420);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Acreditar turno (CU-A-002)";
        Controls.Add(lblDni);
        Controls.Add(txtDni);
        Controls.Add(btnBuscar);
        Controls.Add(lblPaciente);
        Controls.Add(lblTurnos);
        Controls.Add(grid);
        Controls.Add(grpModalidad);
        Controls.Add(btnAcreditar);
        Controls.Add(btnCerrar);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        grpModalidad.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
