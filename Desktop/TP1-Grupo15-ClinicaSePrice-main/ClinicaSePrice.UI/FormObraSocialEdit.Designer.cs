#nullable enable
namespace ClinicaSePrice.UI;

partial class FormObraSocialEdit
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblNombre = null!;
    private TextBox  txtNombre = null!;
    private Label    lblActiva = null!;
    private CheckBox chkActiva = null!;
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
        lblActiva   = new Label();
        chkActiva   = new CheckBox();
        btnGuardar  = new Button();
        btnCancelar = new Button();
        SuspendLayout();

        lblNombre.Location = new Point(25, 29);
        lblNombre.Size     = new Size(70, 23);
        lblNombre.Text     = "Nombre:";

        txtNombre.Location = new Point(105, 26);
        txtNombre.Size     = new Size(260, 23);

        lblActiva.Location = new Point(25, 64);
        lblActiva.Size     = new Size(70, 23);
        lblActiva.Text     = "Activa:";

        chkActiva.Location = new Point(105, 64);
        chkActiva.Size     = new Size(20, 20);
        chkActiva.Checked  = true;
        chkActiva.UseVisualStyleBackColor = true;

        btnGuardar.Location = new Point(105, 105);
        btnGuardar.Size     = new Size(125, 35);
        btnGuardar.Text     = "Guardar";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click   += btnGuardar_Click;

        btnCancelar.Location = new Point(240, 105);
        btnCancelar.Size     = new Size(125, 35);
        btnCancelar.Text     = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = true;
        btnCancelar.Click   += btnCancelar_Click;

        AcceptButton        = btnGuardar;
        CancelButton        = btnCancelar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(400, 165);
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Obra social";
        Controls.Add(lblNombre);
        Controls.Add(txtNombre);
        Controls.Add(lblActiva);
        Controls.Add(chkActiva);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        Load += FormObraSocialEdit_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
