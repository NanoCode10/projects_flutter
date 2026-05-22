#nullable enable
namespace ClinicaSePrice.UI;

partial class FormTipoEstudioEdit
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblNombre      = null!;
    private TextBox  txtNombre      = null!;
    private Label    lblSector      = null!;
    private ComboBox cmbSector      = null!;
    private Label    lblAyuno       = null!;
    private CheckBox chkAyuno       = null!;
    private Label    lblPreparacion = null!;
    private TextBox  txtPreparacion = null!;
    private Label    lblDuracion    = null!;
    private NumericUpDown numDuracion = null!;
    private Button   btnGuardar     = null!;
    private Button   btnCancelar    = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblNombre      = new Label();
        txtNombre      = new TextBox();
        lblSector      = new Label();
        cmbSector      = new ComboBox();
        lblAyuno       = new Label();
        chkAyuno       = new CheckBox();
        lblPreparacion = new Label();
        txtPreparacion = new TextBox();
        lblDuracion    = new Label();
        numDuracion    = new NumericUpDown();
        btnGuardar     = new Button();
        btnCancelar    = new Button();
        ((System.ComponentModel.ISupportInitialize)numDuracion).BeginInit();
        SuspendLayout();

        const int labelX = 25;
        const int inputX = 150;
        const int inputW = 300;
        var y = 25;
        const int rowH = 38;

        void PutLabel(Label l, string text)
        {
            l.Location = new Point(labelX, y + 4);
            l.Size     = new Size(120, 23);
            l.Text     = text;
        }

        PutLabel(lblNombre, "Nombre:");
        txtNombre.Location = new Point(inputX, y);
        txtNombre.Size     = new Size(inputW, 23);
        y += rowH;

        PutLabel(lblSector, "Sector:");
        cmbSector.Location = new Point(inputX, y);
        cmbSector.Size     = new Size(inputW, 23);
        cmbSector.DropDownStyle = ComboBoxStyle.DropDown; // permite escribir uno nuevo
        y += rowH;

        PutLabel(lblAyuno, "Requiere ayuno:");
        chkAyuno.Location = new Point(inputX, y + 2);
        chkAyuno.Size     = new Size(20, 20);
        chkAyuno.UseVisualStyleBackColor = true;
        y += rowH;

        PutLabel(lblPreparacion, "Preparación previa:");
        txtPreparacion.Location  = new Point(inputX, y);
        txtPreparacion.Size      = new Size(inputW, 50);
        txtPreparacion.Multiline = true;
        y += 60;

        PutLabel(lblDuracion, "Duración (min):");
        numDuracion.Location = new Point(inputX, y);
        numDuracion.Size     = new Size(80, 23);
        numDuracion.Minimum  = 1;
        numDuracion.Maximum  = 480;
        numDuracion.Value    = 30;
        y += rowH;

        y += 15;
        btnGuardar.Location = new Point(inputX, y);
        btnGuardar.Size     = new Size(140, 35);
        btnGuardar.Text     = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCancelar.Location = new Point(inputX + 160, y);
        btnCancelar.Size     = new Size(140, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;
        y += 50;

        AcceptButton        = btnGuardar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(480, y);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Tipo de estudio";
        Controls.Add(lblNombre);      Controls.Add(txtNombre);
        Controls.Add(lblSector);      Controls.Add(cmbSector);
        Controls.Add(lblAyuno);       Controls.Add(chkAyuno);
        Controls.Add(lblPreparacion); Controls.Add(txtPreparacion);
        Controls.Add(lblDuracion);    Controls.Add(numDuracion);
        Controls.Add(btnGuardar);     Controls.Add(btnCancelar);
        Load += FormTipoEstudioEdit_Load;
        ((System.ComponentModel.ISupportInitialize)numDuracion).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
