#nullable enable
namespace ClinicaSePrice.UI;

partial class FormAgenda
{
    private System.ComponentModel.IContainer? components = null;
    private Label    lblProfesional = null!;
    private ComboBox cmbProfesional = null!;
    private DataGridView grid = null!;
    private Label    lblTotal = null!;
    private Button   btnNuevo = null!;
    private Button   btnModificar = null!;
    private Button   btnEliminar = null!;
    private Button   btnCerrar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblProfesional = new Label();
        cmbProfesional = new ComboBox();
        grid           = new DataGridView();
        lblTotal       = new Label();
        btnNuevo       = new Button();
        btnModificar   = new Button();
        btnEliminar    = new Button();
        btnCerrar      = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblProfesional.Location = new Point(15, 18);
        lblProfesional.Size     = new Size(80, 23);
        lblProfesional.Text     = "Profesional:";

        cmbProfesional.Location = new Point(100, 15);
        cmbProfesional.Size     = new Size(400, 23);
        cmbProfesional.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProfesional.SelectedIndexChanged += cmbProfesional_SelectedIndexChanged;

        grid.Location              = new Point(15, 55);
        grid.Size                  = new Size(660, 360);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;
        grid.DoubleClick          += grid_DoubleClick;

        lblTotal.Location = new Point(15, 425);
        lblTotal.Size     = new Size(200, 23);
        lblTotal.Text     = "";

        btnNuevo.Location = new Point(15, 455);
        btnNuevo.Size     = new Size(120, 35);
        btnNuevo.Text     = "Nuevo bloque";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click   += btnNuevo_Click;

        btnModificar.Location = new Point(145, 455);
        btnModificar.Size     = new Size(120, 35);
        btnModificar.Text     = "Modificar";
        btnModificar.UseVisualStyleBackColor = true;
        btnModificar.Click   += btnModificar_Click;

        btnEliminar.Location = new Point(275, 455);
        btnEliminar.Size     = new Size(120, 35);
        btnEliminar.Text     = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click   += btnEliminar_Click;

        btnCerrar.Location = new Point(555, 455);
        btnCerrar.Size     = new Size(120, 35);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(690, 505);
        StartPosition       = FormStartPosition.CenterParent;
        MinimumSize         = new Size(600, 450);
        Text                = "Agenda de profesionales";
        Controls.Add(lblProfesional);
        Controls.Add(cmbProfesional);
        Controls.Add(grid);
        Controls.Add(lblTotal);
        Controls.Add(btnNuevo);
        Controls.Add(btnModificar);
        Controls.Add(btnEliminar);
        Controls.Add(btnCerrar);
        Load += FormAgenda_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
