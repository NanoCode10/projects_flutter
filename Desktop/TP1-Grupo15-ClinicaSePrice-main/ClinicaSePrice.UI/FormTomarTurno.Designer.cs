#nullable enable
namespace ClinicaSePrice.UI;

partial class FormTomarTurno
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblEspecialidad = null!;
    private ComboBox cmbEspecialidad = null!;
    private Label    lblProfesional  = null!;
    private ComboBox cmbProfesional  = null!;
    private Label    lblDesde        = null!;
    private DateTimePicker dtpDesde  = null!;
    private Label    lblHasta        = null!;
    private DateTimePicker dtpHasta  = null!;
    private Button   btnVerDisponibilidad = null!;
    private DataGridView grid        = null!;
    private Label    lblSlots        = null!;
    private GroupBox grpPaciente     = null!;
    private Label    lblDni          = null!;
    private TextBox  txtDni          = null!;
    private Button   btnBuscarPaciente = null!;
    private Label    lblPaciente     = null!;
    private Button   btnRegistrarPaciente = null!;
    private Button   btnConfirmar    = null!;
    private Button   btnCerrar       = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblEspecialidad      = new Label();
        cmbEspecialidad      = new ComboBox();
        lblProfesional       = new Label();
        cmbProfesional       = new ComboBox();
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

        // Fila 1: especialidad + profesional
        lblEspecialidad.Location = new Point(15, 18);
        lblEspecialidad.Size     = new Size(80, 23);
        lblEspecialidad.Text     = "Especialidad:";

        cmbEspecialidad.Location = new Point(100, 15);
        cmbEspecialidad.Size     = new Size(220, 23);
        cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEspecialidad.SelectedIndexChanged += cmbEspecialidad_SelectedIndexChanged;

        lblProfesional.Location = new Point(340, 18);
        lblProfesional.Size     = new Size(75, 23);
        lblProfesional.Text     = "Profesional:";

        cmbProfesional.Location = new Point(420, 15);
        cmbProfesional.Size     = new Size(260, 23);
        cmbProfesional.DropDownStyle = ComboBoxStyle.DropDownList;

        // Fila 2: rango fechas + ver disponibilidad
        lblDesde.Location = new Point(15, 50);
        lblDesde.Size     = new Size(50, 23);
        lblDesde.Text     = "Desde:";

        dtpDesde.Location = new Point(100, 47);
        dtpDesde.Size     = new Size(120, 23);
        dtpDesde.Format   = DateTimePickerFormat.Short;

        lblHasta.Location = new Point(235, 50);
        lblHasta.Size     = new Size(45, 23);
        lblHasta.Text     = "Hasta:";

        dtpHasta.Location = new Point(285, 47);
        dtpHasta.Size     = new Size(120, 23);
        dtpHasta.Format   = DateTimePickerFormat.Short;

        btnVerDisponibilidad.Location = new Point(420, 46);
        btnVerDisponibilidad.Size     = new Size(160, 27);
        btnVerDisponibilidad.Text     = "Ver disponibilidad";
        btnVerDisponibilidad.UseVisualStyleBackColor = true;
        btnVerDisponibilidad.Click   += btnVerDisponibilidad_Click;

        // Grid de slots
        grid.Location              = new Point(15, 85);
        grid.Size                  = new Size(665, 240);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;

        lblSlots.Location = new Point(15, 330);
        lblSlots.Size     = new Size(500, 20);
        lblSlots.Text     = "";

        // Grupo paciente
        grpPaciente.Location = new Point(15, 355);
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

        lblPaciente.Location  = new Point(15, 58);
        lblPaciente.Size      = new Size(635, 23);
        lblPaciente.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaciente.Text      = "(sin paciente seleccionado)";

        grpPaciente.Controls.Add(lblDni);
        grpPaciente.Controls.Add(txtDni);
        grpPaciente.Controls.Add(btnBuscarPaciente);
        grpPaciente.Controls.Add(btnRegistrarPaciente);
        grpPaciente.Controls.Add(lblPaciente);

        // Botones finales
        btnConfirmar.Location = new Point(420, 460);
        btnConfirmar.Size     = new Size(140, 35);
        btnConfirmar.Text     = "Confirmar turno";
        btnConfirmar.UseVisualStyleBackColor = true;
        btnConfirmar.Click   += btnConfirmar_Click;

        btnCerrar.Location = new Point(570, 460);
        btnCerrar.Size     = new Size(110, 35);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(695, 510);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        Text                = "Tomar turno de consultorio (CU-A-001)";
        Controls.Add(lblEspecialidad);
        Controls.Add(cmbEspecialidad);
        Controls.Add(lblProfesional);
        Controls.Add(cmbProfesional);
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
        Load += FormTomarTurno_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        grpPaciente.ResumeLayout(false);
        grpPaciente.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
