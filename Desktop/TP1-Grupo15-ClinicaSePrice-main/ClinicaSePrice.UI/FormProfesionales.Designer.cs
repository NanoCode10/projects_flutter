#nullable enable
namespace ClinicaSePrice.UI;

partial class FormProfesionales
{
    private System.ComponentModel.IContainer? components = null;
    private Label   lblBuscar = null!;
    private TextBox txtBuscar = null!;
    private Button  btnBuscar = null!;
    private Button  btnLimpiar = null!;
    private DataGridView grid = null!;
    private Label   lblTotal = null!;
    private Button  btnNuevo = null!;
    private Button  btnModificar = null!;
    private Button  btnToggleEstado = null!;
    private Button  btnCerrar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblBuscar       = new Label();
        txtBuscar       = new TextBox();
        btnBuscar       = new Button();
        btnLimpiar      = new Button();
        grid            = new DataGridView();
        lblTotal        = new Label();
        btnNuevo        = new Button();
        btnModificar    = new Button();
        btnToggleEstado = new Button();
        btnCerrar       = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblBuscar.Location = new Point(15, 18);
        lblBuscar.Size     = new Size(210, 23);
        lblBuscar.Text     = "Buscar (DNI / nombre / matrícula / esp.):";

        txtBuscar.Location = new Point(230, 15);
        txtBuscar.Size     = new Size(250, 23);
        txtBuscar.KeyDown += txtBuscar_KeyDown;

        btnBuscar.Location = new Point(490, 14);
        btnBuscar.Size     = new Size(85, 25);
        btnBuscar.Text     = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click   += btnBuscar_Click;

        btnLimpiar.Location = new Point(580, 14);
        btnLimpiar.Size     = new Size(85, 25);
        btnLimpiar.Text     = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click   += btnLimpiar_Click;

        grid.Location              = new Point(15, 55);
        grid.Size                  = new Size(820, 380);
        grid.AllowUserToAddRows    = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly              = true;
        grid.MultiSelect           = false;
        grid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible     = false;
        grid.DoubleClick          += grid_DoubleClick;

        lblTotal.Location = new Point(15, 445);
        lblTotal.Size     = new Size(200, 23);
        lblTotal.Text     = "";

        btnNuevo.Location = new Point(15, 475);
        btnNuevo.Size     = new Size(120, 35);
        btnNuevo.Text     = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click   += btnNuevo_Click;

        btnModificar.Location = new Point(145, 475);
        btnModificar.Size     = new Size(120, 35);
        btnModificar.Text     = "Modificar";
        btnModificar.UseVisualStyleBackColor = true;
        btnModificar.Click   += btnModificar_Click;

        btnToggleEstado.Location = new Point(275, 475);
        btnToggleEstado.Size     = new Size(150, 35);
        btnToggleEstado.Text     = "Activar / Desactivar";
        btnToggleEstado.UseVisualStyleBackColor = true;
        btnToggleEstado.Click   += btnToggleEstado_Click;

        btnCerrar.Location = new Point(715, 475);
        btnCerrar.Size     = new Size(120, 35);
        btnCerrar.Text     = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = true;
        btnCerrar.Click   += btnCerrar_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(850, 525);
        StartPosition       = FormStartPosition.CenterParent;
        MinimumSize         = new Size(700, 450);
        Text                = "Gestión de profesionales";
        Controls.Add(lblBuscar);
        Controls.Add(txtBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(btnLimpiar);
        Controls.Add(grid);
        Controls.Add(lblTotal);
        Controls.Add(btnNuevo);
        Controls.Add(btnModificar);
        Controls.Add(btnToggleEstado);
        Controls.Add(btnCerrar);
        Load += FormProfesionales_Load;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
