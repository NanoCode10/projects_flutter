#nullable enable
namespace ClinicaSePrice.UI;

partial class FormLlamador
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblProfesional = null!;
    private Label    lblSector      = null!;
    private ComboBox cmbSector      = null!;
    private Button   btnRefrescar   = null!;
    private DataGridView grid       = null!;
    private Label    lblEstado      = null!;
    private Button   btnLlamarSiguiente = null!;
    private Button   btnAtender     = null!;
    private Button   btnAusente     = null!;
    private Button   btnCerrar      = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblProfesional     = new Label();
        lblSector          = new Label();
        cmbSector          = new ComboBox();
        btnRefrescar       = new Button();
        grid               = new DataGridView();
        lblEstado          = new Label();
        btnLlamarSiguiente = new Button();
        btnAtender         = new Button();
        btnAusente         = new Button();
        btnCerrar          = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblProfesional.Location = new Point(15, 15);
        lblProfesional.Size     = new Size(720, 23);
        lblProfesional.Font     = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProfesional.Text     = "Profesional:";

        lblSector.Location = new Point(15, 48);
        lblSector.Size     = new Size(50, 23);
        lblSector.Text     = "Sector:";

        cmbSector.Location = new Point(70, 45);
        cmbSector.Size     = new Size(300, 23);
        cmbSector.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSector.SelectedIndexChanged += cmbSector_SelectedIndexChanged;

        btnRefrescar.Location = new Point(385, 44);
        btnRefrescar.Size     = new Size(100, 26);
        btnRefrescar.Text     = "Refrescar";
        btnRefrescar.UseVisualStyleBackColor = true;
        btnRefrescar.Click   += btnRefrescar_Click;

        grid.Location              = new Point(15, 80);
        grid.Size                  = new Size(720, 320);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;

        lblEstado.Location = new Point(15, 408);
        lblEstado.Size     = new Size(720, 20);
        lblEstado.Text     = "";

        btnLlamarSiguiente.Location = new Point(15, 435);
        btnLlamarSiguiente.Size     = new Size(150, 38);
        btnLlamarSiguiente.Text     = "Llamar siguiente";
        btnLlamarSiguiente.UseVisualStyleBackColor = true;
        btnLlamarSiguiente.Click   += btnLlamarSiguiente_Click;

        btnAtender.Location = new Point(175, 435);
        btnAtender.Size     = new Size(130, 38);
        btnAtender.Text     = "Atender";
        btnAtender.UseVisualStyleBackColor = true;
        btnAtender.Click   += btnAtender_Click;

        btnAusente.Location = new Point(315, 435);
        btnAusente.Size     = new Size(130, 38);
        btnAusente.Text     = "Marcar ausente";
        btnAusente.UseVisualStyleBackColor = true;
        btnAusente.Click   += btnAusente_Click;

        btnCerrar.Location = new Point(635, 435);
        btnCerrar.Size     = new Size(100, 38);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(750, 490);
        StartPosition       = FormStartPosition.CenterParent;
        Text                = "Llamador / Cola de espera (CU-A-003)";
        Controls.Add(lblProfesional);
        Controls.Add(lblSector);
        Controls.Add(cmbSector);
        Controls.Add(btnRefrescar);
        Controls.Add(grid);
        Controls.Add(lblEstado);
        Controls.Add(btnLlamarSiguiente);
        Controls.Add(btnAtender);
        Controls.Add(btnAusente);
        Controls.Add(btnCerrar);
        Load += FormLlamador_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
