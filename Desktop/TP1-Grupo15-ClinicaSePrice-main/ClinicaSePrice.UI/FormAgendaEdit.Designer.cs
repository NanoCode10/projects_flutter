#nullable enable
namespace ClinicaSePrice.UI;

partial class FormAgendaEdit
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblDia        = null!;
    private ComboBox cmbDia        = null!;
    private Label    lblInicio     = null!;
    private DateTimePicker dtpInicio = null!;
    private Label    lblFin        = null!;
    private DateTimePicker dtpFin  = null!;
    private Label    lblDuracion   = null!;
    private NumericUpDown numDuracion = null!;
    private Label    lblConsultorio = null!;
    private TextBox  txtConsultorio = null!;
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
        lblDia         = new Label();
        cmbDia         = new ComboBox();
        lblInicio      = new Label();
        dtpInicio      = new DateTimePicker();
        lblFin         = new Label();
        dtpFin         = new DateTimePicker();
        lblDuracion    = new Label();
        numDuracion    = new NumericUpDown();
        lblConsultorio = new Label();
        txtConsultorio = new TextBox();
        btnGuardar     = new Button();
        btnCancelar    = new Button();
        ((System.ComponentModel.ISupportInitialize)numDuracion).BeginInit();
        SuspendLayout();

        const int labelX = 25;
        const int inputX = 150;
        const int inputW = 200;
        var y = 25;
        const int rowH = 38;

        void PutLabel(Label l, string text)
        {
            l.Location = new Point(labelX, y + 4);
            l.Size     = new Size(120, 23);
            l.Text     = text;
        }

        PutLabel(lblDia, "Día:");
        cmbDia.Location = new Point(inputX, y);
        cmbDia.Size     = new Size(inputW, 23);
        cmbDia.DropDownStyle = ComboBoxStyle.DropDownList;
        y += rowH;

        PutLabel(lblInicio, "Hora inicio:");
        dtpInicio.Location      = new Point(inputX, y);
        dtpInicio.Size          = new Size(inputW, 23);
        dtpInicio.Format        = DateTimePickerFormat.Time;
        dtpInicio.ShowUpDown    = true;
        y += rowH;

        PutLabel(lblFin, "Hora fin:");
        dtpFin.Location      = new Point(inputX, y);
        dtpFin.Size          = new Size(inputW, 23);
        dtpFin.Format        = DateTimePickerFormat.Time;
        dtpFin.ShowUpDown    = true;
        y += rowH;

        PutLabel(lblDuracion, "Duración turno (min):");
        numDuracion.Location = new Point(inputX, y);
        numDuracion.Size     = new Size(80, 23);
        numDuracion.Minimum  = 1;
        numDuracion.Maximum  = 240;
        numDuracion.Value    = 20;
        y += rowH;

        PutLabel(lblConsultorio, "Consultorio:");
        txtConsultorio.Location = new Point(inputX, y);
        txtConsultorio.Size     = new Size(inputW, 23);
        y += rowH;

        y += 15;
        btnGuardar.Location = new Point(inputX, y);
        btnGuardar.Size     = new Size(95, 35);
        btnGuardar.Text     = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCancelar.Location = new Point(inputX + 105, y);
        btnCancelar.Size     = new Size(95, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;
        y += 50;

        AcceptButton        = btnGuardar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(380, y);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Bloque de agenda";

        Controls.Add(lblDia);         Controls.Add(cmbDia);
        Controls.Add(lblInicio);      Controls.Add(dtpInicio);
        Controls.Add(lblFin);         Controls.Add(dtpFin);
        Controls.Add(lblDuracion);    Controls.Add(numDuracion);
        Controls.Add(lblConsultorio); Controls.Add(txtConsultorio);
        Controls.Add(btnGuardar);     Controls.Add(btnCancelar);

        Load += FormAgendaEdit_Load;
        ((System.ComponentModel.ISupportInitialize)numDuracion).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
