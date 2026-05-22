#nullable enable
namespace ClinicaSePrice.UI;

partial class FormInsumoEdit
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblNombre = null!;
    private TextBox  txtNombre = null!;
    private Label    lblActual = null!;
    private NumericUpDown numActual = null!;
    private Label    lblMinimo = null!;
    private NumericUpDown numMinimo = null!;
    private Button   btnGuardar = null!;
    private Button   btnCancelar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblNombre   = new Label();
        txtNombre   = new TextBox();
        lblActual   = new Label();
        numActual   = new NumericUpDown();
        lblMinimo   = new Label();
        numMinimo   = new NumericUpDown();
        btnGuardar  = new Button();
        btnCancelar = new Button();
        ((System.ComponentModel.ISupportInitialize)numActual).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMinimo).BeginInit();
        SuspendLayout();

        const int labelX = 25;
        const int inputX = 150;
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
        txtNombre.Size     = new Size(260, 23);
        y += rowH;

        PutLabel(lblActual, "Stock actual:");
        numActual.Location = new Point(inputX, y);
        numActual.Size     = new Size(100, 23);
        numActual.Minimum  = 0;
        numActual.Maximum  = 1000000;
        y += rowH;

        PutLabel(lblMinimo, "Stock mínimo:");
        numMinimo.Location = new Point(inputX, y);
        numMinimo.Size     = new Size(100, 23);
        numMinimo.Minimum  = 0;
        numMinimo.Maximum  = 1000000;
        y += rowH;

        y += 15;
        btnGuardar.Location = new Point(inputX, y);
        btnGuardar.Size     = new Size(125, 35);
        btnGuardar.Text     = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCancelar.Location = new Point(inputX + 135, y);
        btnCancelar.Size     = new Size(125, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;
        y += 50;

        AcceptButton        = btnGuardar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(440, y);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Insumo";
        Controls.Add(lblNombre); Controls.Add(txtNombre);
        Controls.Add(lblActual); Controls.Add(numActual);
        Controls.Add(lblMinimo); Controls.Add(numMinimo);
        Controls.Add(btnGuardar); Controls.Add(btnCancelar);
        Load += FormInsumoEdit_Load;
        ((System.ComponentModel.ISupportInitialize)numActual).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMinimo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
