#nullable enable
namespace ClinicaSePrice.UI;

partial class FormHistoriaClinica
{
    private System.ComponentModel.IContainer? components = null;
    private Panel    pnlBuscar     = null!;
    private Label    lblDni        = null!;
    private TextBox  txtDni        = null!;
    private Button   btnBuscar     = null!;
    private Label    lblPaciente   = null!;
    private Label    lblEntradas   = null!;
    private DataGridView grid      = null!;
    private TextBox  txtDetalle    = null!;
    private GroupBox grpNuevaAtencion = null!;
    private Label    lblSintomas      = null!;
    private TextBox  txtSintomas      = null!;
    private Label    lblDiagnostico   = null!;
    private TextBox  txtDiagnostico   = null!;
    private Label    lblTratamiento   = null!;
    private TextBox  txtTratamiento   = null!;
    private Label    lblObservaciones = null!;
    private TextBox  txtObservaciones = null!;
    private Button   btnGuardar    = null!;
    private Button   btnCerrar     = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBuscar        = new Panel();
        lblDni           = new Label();
        txtDni           = new TextBox();
        btnBuscar        = new Button();
        lblPaciente      = new Label();
        lblEntradas      = new Label();
        grid             = new DataGridView();
        txtDetalle       = new TextBox();
        grpNuevaAtencion = new GroupBox();
        lblSintomas      = new Label();
        txtSintomas      = new TextBox();
        lblDiagnostico   = new Label();
        txtDiagnostico   = new TextBox();
        lblTratamiento   = new Label();
        txtTratamiento   = new TextBox();
        lblObservaciones = new Label();
        txtObservaciones = new TextBox();
        btnGuardar       = new Button();
        btnCerrar        = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        pnlBuscar.SuspendLayout();
        grpNuevaAtencion.SuspendLayout();
        SuspendLayout();

        // Panel de búsqueda (solo modo consulta)
        pnlBuscar.Location = new Point(15, 12);
        pnlBuscar.Size     = new Size(740, 35);
        lblDni.Location = new Point(0, 7);
        lblDni.Size     = new Size(35, 23);
        lblDni.Text     = "DNI:";
        txtDni.Location = new Point(40, 4);
        txtDni.Size     = new Size(150, 23);
        btnBuscar.Location = new Point(200, 3);
        btnBuscar.Size     = new Size(90, 26);
        btnBuscar.Text     = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click   += btnBuscar_Click;
        pnlBuscar.Controls.Add(lblDni);
        pnlBuscar.Controls.Add(txtDni);
        pnlBuscar.Controls.Add(btnBuscar);

        lblPaciente.Location = new Point(15, 52);
        lblPaciente.Size     = new Size(740, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "(sin paciente)";

        lblEntradas.Location = new Point(15, 78);
        lblEntradas.Size     = new Size(740, 20);
        lblEntradas.Text     = "";

        grid.Location              = new Point(15, 100);
        grid.Size                  = new Size(740, 170);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;
        grid.SelectionChanged     += grid_SelectionChanged;

        txtDetalle.Location   = new Point(15, 278);
        txtDetalle.Size       = new Size(740, 120);
        txtDetalle.Multiline  = true;
        txtDetalle.ReadOnly   = true;
        txtDetalle.ScrollBars = ScrollBars.Vertical;
        txtDetalle.BackColor  = SystemColors.Control;

        // Grupo nueva atención (solo modo atención)
        grpNuevaAtencion.Location = new Point(15, 405);
        grpNuevaAtencion.Size     = new Size(740, 230);
        grpNuevaAtencion.Text     = "Nueva atención";

        int LblY(int row) => 25 + row * 50;

        lblSintomas.Location = new Point(15, LblY(0));
        lblSintomas.Size     = new Size(95, 23);
        lblSintomas.Text     = "Síntomas:";
        txtSintomas.Location = new Point(115, LblY(0));
        txtSintomas.Size     = new Size(605, 40);
        txtSintomas.Multiline = true;

        lblDiagnostico.Location = new Point(15, LblY(1));
        lblDiagnostico.Size     = new Size(95, 23);
        lblDiagnostico.Text     = "Diagnóstico:";
        txtDiagnostico.Location = new Point(115, LblY(1));
        txtDiagnostico.Size     = new Size(605, 40);
        txtDiagnostico.Multiline = true;

        lblTratamiento.Location = new Point(15, LblY(2));
        lblTratamiento.Size     = new Size(95, 23);
        lblTratamiento.Text     = "Tratamiento:";
        txtTratamiento.Location = new Point(115, LblY(2));
        txtTratamiento.Size     = new Size(605, 40);
        txtTratamiento.Multiline = true;

        lblObservaciones.Location = new Point(15, LblY(3));
        lblObservaciones.Size     = new Size(95, 23);
        lblObservaciones.Text     = "Observac.:";
        txtObservaciones.Location = new Point(115, LblY(3));
        txtObservaciones.Size     = new Size(605, 40);
        txtObservaciones.Multiline = true;

        grpNuevaAtencion.Controls.Add(lblSintomas);
        grpNuevaAtencion.Controls.Add(txtSintomas);
        grpNuevaAtencion.Controls.Add(lblDiagnostico);
        grpNuevaAtencion.Controls.Add(txtDiagnostico);
        grpNuevaAtencion.Controls.Add(lblTratamiento);
        grpNuevaAtencion.Controls.Add(txtTratamiento);
        grpNuevaAtencion.Controls.Add(lblObservaciones);
        grpNuevaAtencion.Controls.Add(txtObservaciones);

        btnGuardar.Location = new Point(495, 648);
        btnGuardar.Size     = new Size(150, 38);
        btnGuardar.Text     = "Guardar atención";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCerrar.Location = new Point(655, 648);
        btnCerrar.Size     = new Size(100, 38);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(770, 700);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Historia clínica";
        Controls.Add(pnlBuscar);
        Controls.Add(lblPaciente);
        Controls.Add(lblEntradas);
        Controls.Add(grid);
        Controls.Add(txtDetalle);
        Controls.Add(grpNuevaAtencion);
        Controls.Add(btnGuardar);
        Controls.Add(btnCerrar);
        Load += FormHistoriaClinica_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        pnlBuscar.ResumeLayout(false);
        pnlBuscar.PerformLayout();
        grpNuevaAtencion.ResumeLayout(false);
        grpNuevaAtencion.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
