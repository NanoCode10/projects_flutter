#nullable enable
namespace ClinicaSePrice.UI;

partial class FormTomarTurnoEstudio
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblTipoEstudio = null!;
    private ComboBox cmbTipoEstudio = null!;
    private Label    lblPreparacion = null!;
    private Label    lblDesde       = null!;
    private DateTimePicker dtpDesde = null!;
    private Label    lblHasta       = null!;
    private DateTimePicker dtpHasta = null!;
    private Button   btnVerDisponibilidad = null!;
    private DataGridView grid       = null!;
    private Label    lblSlots       = null!;
    private GroupBox grpPaciente    = null!;
    private Label    lblDni         = null!;
    private TextBox  txtDni         = null!;
    private Button   btnBuscarPaciente = null!;
    private Label    lblPaciente    = null!;
    private Button   btnRegistrarPaciente = null!;
    private Button   btnConfirmar   = null!;
    private Button   btnCerrar      = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTipoEstudio       = new Label();
        cmbTipoEstudio       = new ComboBox();
        lblPreparacion       = new Label();
        lblDesde             = new Label();
        dtpDesde             = new DateTimePicker();
        lblHasta             = new Label();
        dtpHasta             = new DateTimePicker();
        btnVerDisponibilidad = new Button();
        grid                 = new DataGridView();
        lblSlots             = new Label();
        grpPaciente          = new GroupBox();
        lblDni               = new Label();
        txtDni               = new TextBox();
        btnBuscarPaciente    = new Button();
        lblPaciente          = new Label();
        btnRegistrarPaciente = new Button();
        btnConfirmar         = new Button();
        btnCerrar            = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        grpPaciente.SuspendLayout();
        SuspendLayout();

        lblTipoEstudio.Location = new Point(15, 18);
        lblTipoEstudio.Size     = new Size(95, 23);
        lblTipoEstudio.Text     = "Tipo de estudio:";

        cmbTipoEstudio.Location = new Point(115, 15);
        cmbTipoEstudio.Size     = new Size(300, 23);
        cmbTipoEstudio.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTipoEstudio.SelectedIndexChanged += cmbTipoEstudio_SelectedIndexChanged;

        lblPreparacion.Location  = new Point(15, 45);
        lblPreparacion.Size      = new Size(665, 23);
        lblPreparacion.ForeColor = Color.DarkSlateBlue;
        lblPreparacion.Text      = "";

        lblDesde.Location = new Point(15, 75);
        lblDesde.Size     = new Size(50, 23);
        lblDesde.Text     = "Desde:";

        dtpDesde.Location = new Point(115, 72);
        dtpDesde.Size     = new Size(120, 23);
        dtpDesde.Format   = DateTimePickerFormat.Short;

        lblHasta.Location = new Point(250, 75);
        lblHasta.Size     = new Size(45, 23);
        lblHasta.Text     = "Hasta:";

        dtpHasta.Location = new Point(300, 72);
        dtpHasta.Size     = new Size(120, 23);
        dtpHasta.Format   = DateTimePickerFormat.Short;

        btnVerDisponibilidad.Location = new Point(435, 71);
        btnVerDisponibilidad.Size     = new Size(160, 27);
        btnVerDisponibilidad.Text     = "Ver disponibilidad";
        btnVerDisponibilidad.UseVisualStyleBackColor = true;
        btnVerDisponibilidad.Click   += btnVerDisponibilidad_Click;

        grid.Location              = new Point(15, 108);
        grid.Size                  = new Size(665, 215);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;

        lblSlots.Location = new Point(15, 328);
        lblSlots.Size     = new Size(500, 20);
        lblSlots.Text     = "";

        grpPaciente.Location = new Point(15, 353);
        grpPaciente.Size     = new Size(665, 90);
        grpPaciente.Text     = "Paciente";

        lblDni.Location = new Point(15, 30);
        lblDni.Size     = new Size(35, 23);
        lblDni.Text     = "DNI:";

        txtDni.Location = new Point(55, 27);
        txtDni.Size     = new Size(140, 23);

        btnBuscarPaciente.Location = new Point(205, 26);
        btnBuscarPaciente.Size     = new Size(90, 26);
        btnBuscarPaciente.Text     = "Buscar";
        btnBuscarPaciente.UseVisualStyleBackColor = true;
        btnBuscarPaciente.Click   += btnBuscarPaciente_Click;

        btnRegistrarPaciente.Location = new Point(530, 26);
        btnRegistrarPaciente.Size     = new Size(120, 26);
        btnRegistrarPaciente.Text     = "Registrar nuevo";
        btnRegistrarPaciente.UseVisualStyleBackColor = true;
        btnRegistrarPaciente.Click   += btnRegistrarPaciente_Click;

        lblPaciente.Location = new Point(15, 58);
        lblPaciente.Size     = new Size(635, 23);
        lblPaciente.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text     = "(sin paciente seleccionado)";

        grpPaciente.Controls.Add(lblDni);
        grpPaciente.Controls.Add(txtDni);
        grpPaciente.Controls.Add(btnBuscarPaciente);
        grpPaciente.Controls.Add(btnRegistrarPaciente);
        grpPaciente.Controls.Add(lblPaciente);

        btnConfirmar.Location = new Point(420, 458);
        btnConfirmar.Size     = new Size(140, 35);
        btnConfirmar.Text     = "Confirmar turno";
        btnConfirmar.UseVisualStyleBackColor = true;
        btnConfirmar.Click   += btnConfirmar_Click;

        btnCerrar.Location = new Point(570, 458);
        btnCerrar.Size     = new Size(110, 35);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(695, 508);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Tomar turno de estudio (CU-B-001)";
        Controls.Add(lblTipoEstudio);
        Controls.Add(cmbTipoEstudio);
        Controls.Add(lblPreparacion);
        Controls.Add(lblDesde);
        Controls.Add(dtpDesde);
        Controls.Add(lblHasta);
        Controls.Add(dtpHasta);
        Controls.Add(btnVerDisponibilidad);
        Controls.Add(grid);
        Controls.Add(lblSlots);
        Controls.Add(grpPaciente);
        Controls.Add(btnConfirmar);
        Controls.Add(btnCerrar);
        Load += FormTomarTurnoEstudio_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        grpPaciente.ResumeLayout(false);
        grpPaciente.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
