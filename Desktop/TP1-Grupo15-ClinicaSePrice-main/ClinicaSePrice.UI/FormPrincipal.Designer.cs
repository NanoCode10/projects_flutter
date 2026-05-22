#nullable enable
namespace ClinicaSePrice.UI;

partial class FormPrincipal
{
    private System.ComponentModel.IContainer? components = null;

    private GroupBox grpAdmin       = null!;
    private GroupBox grpCircuitoA   = null!;
    private GroupBox grpCircuitoB   = null!;
    private GroupBox grpSesion      = null!;

    private Label  lblBienvenida     = null!;
    private Button btnPacientes      = null!;
    private Button btnProfesionales  = null!;
    private Button btnAgenda         = null!;
    private Button btnTiposEstudio   = null!;
    private Button btnInsumos        = null!;
    private Button btnObrasSociales  = null!;
    private Button btnTomarTurno       = null!;
    private Button btnTomarTurnoEstudio= null!;
    private Button btnAcreditarTurno   = null!;
    private Button btnAcreditarEstudio = null!;
    private Button btnLabSinTurno      = null!;
    private Button btnLlamador       = null!;
    private Button btnAtencionEstudios = null!;
    private Button btnHistoriaClinica= null!;
    private Button btnEstudios       = null!;
    private Button btnSalir          = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpAdmin            = new GroupBox();
        grpCircuitoA        = new GroupBox();
        grpCircuitoB        = new GroupBox();
        grpSesion           = new GroupBox();
        lblBienvenida       = new Label();
        btnPacientes        = new Button();
        btnProfesionales    = new Button();
        btnAgenda           = new Button();
        btnTiposEstudio     = new Button();
        btnInsumos          = new Button();
        btnObrasSociales    = new Button();
        btnTomarTurno       = new Button();
        btnTomarTurnoEstudio= new Button();
        btnAcreditarTurno   = new Button();
        btnAcreditarEstudio = new Button();
        btnLabSinTurno      = new Button();
        btnLlamador         = new Button();
        btnAtencionEstudios = new Button();
        btnHistoriaClinica  = new Button();
        btnEstudios         = new Button();
        btnSalir            = new Button();
        grpAdmin.SuspendLayout();
        grpCircuitoA.SuspendLayout();
        grpCircuitoB.SuspendLayout();
        grpSesion.SuspendLayout();
        SuspendLayout();

        const int grpW = 380;
        const int grpH = 318;
        const int colL = 15;
        const int colR = 15 + grpW + 12;
        const int rowT = 15;
        const int rowB = 15 + grpH + 12;
        const int btnW = 350;
        const int btnX = 15;
        const int btnH = 38;
        const int paso = 45;
        const int firstY = 30;

        // Apila los botones dentro de un GroupBox.
        static void Apilar(GroupBox g, params Button[] botones)
        {
            var y = firstY;
            foreach (var b in botones)
            {
                b.Location = new Point(btnX, y);
                b.Size     = new Size(btnW, btnH);
                b.UseVisualStyleBackColor = true;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding   = new Padding(12, 0, 0, 0);
                g.Controls.Add(b);
                y += paso;
            }
        }

        // ---- Cuadrante 1: Administración (sup-izq) ----
        grpAdmin.Location = new Point(colL, rowT);
        grpAdmin.Size     = new Size(grpW, grpH);
        grpAdmin.Text     = "Administración";
        btnPacientes.Text       = "Gestión de pacientes (ABM)";
        btnProfesionales.Text   = "Gestión de profesionales (ABM)";
        btnAgenda.Text          = "Agenda de profesionales";
        btnTiposEstudio.Text    = "Tipos de estudio (ABM)";
        btnInsumos.Text         = "Insumos (ABM / stock)";
        btnObrasSociales.Text   = "Obras sociales (ABM)";
        Apilar(grpAdmin, btnPacientes, btnProfesionales, btnAgenda,
                          btnTiposEstudio, btnInsumos, btnObrasSociales);

        // ---- Cuadrante 2: Circuito A · Consultorios (sup-der) ----
        grpCircuitoA.Location = new Point(colR, rowT);
        grpCircuitoA.Size     = new Size(grpW, grpH);
        grpCircuitoA.Text     = "Circuito A · Consultorios externos";
        btnTomarTurno.Text      = "Tomar turno consultorio   (CU-A-001)";
        btnAcreditarTurno.Text  = "Acreditar turno consultorio   (CU-A-002)";
        btnLlamador.Text        = "Llamador consultorio   (CU-A-003)";
        btnHistoriaClinica.Text = "Historia clínica";
        Apilar(grpCircuitoA, btnTomarTurno, btnAcreditarTurno,
                             btnLlamador, btnHistoriaClinica);

        // ---- Cuadrante 3: Circuito B · Estudios (inf-izq) ----
        grpCircuitoB.Location = new Point(colL, rowB);
        grpCircuitoB.Size     = new Size(grpW, grpH);
        grpCircuitoB.Text     = "Circuito B · Estudios clínicos";
        btnTomarTurnoEstudio.Text = "Tomar turno estudio   (CU-B-001)";
        btnAcreditarEstudio.Text  = "Acreditar turno estudio   (CU-B-002C)";
        btnLabSinTurno.Text       = "Laboratorio sin turno   (CU-B-002A)";
        btnEstudios.Text          = "Solicitar estudio guardia/internación   (CU-B-002B)";
        btnAtencionEstudios.Text  = "Atención de estudios   (CU-B-003)";
        Apilar(grpCircuitoB, btnTomarTurnoEstudio, btnAcreditarEstudio,
                             btnLabSinTurno, btnEstudios, btnAtencionEstudios);

        // ---- Cuadrante 4: Sesión (inf-der) ----
        grpSesion.Location = new Point(colR, rowB);
        grpSesion.Size     = new Size(grpW, grpH);
        grpSesion.Text     = "Sesión";
        lblBienvenida.Location = new Point(btnX, firstY);
        lblBienvenida.Size     = new Size(btnW, 50);
        lblBienvenida.Font     = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSalir.Location = new Point(btnX, grpH - btnH - 18);
        btnSalir.Size     = new Size(btnW, btnH);
        btnSalir.Text     = "Cerrar sesión";
        btnSalir.UseVisualStyleBackColor = true;
        grpSesion.Controls.Add(lblBienvenida);
        grpSesion.Controls.Add(btnSalir);

        // Handlers (sin cambios respecto a la versión en lista)
        btnPacientes.Click       += btnPacientes_Click;
        btnProfesionales.Click   += btnProfesionales_Click;
        btnAgenda.Click          += btnAgenda_Click;
        btnTiposEstudio.Click    += btnTiposEstudio_Click;
        btnInsumos.Click         += btnInsumos_Click;
        btnObrasSociales.Click   += btnObrasSociales_Click;
        btnTomarTurno.Click        += btnTomarTurno_Click;
        btnTomarTurnoEstudio.Click += btnTomarTurnoEstudio_Click;
        btnAcreditarTurno.Click    += btnAcreditarTurno_Click;
        btnAcreditarEstudio.Click  += btnAcreditarEstudio_Click;
        btnLabSinTurno.Click       += btnLabSinTurno_Click;
        btnLlamador.Click        += btnLlamador_Click;
        btnAtencionEstudios.Click+= btnAtencionEstudios_Click;
        btnHistoriaClinica.Click += btnHistoriaClinica_Click;
        btnEstudios.Click        += btnEstudios_Click;
        btnSalir.Click           += btnSalir_Click;

        // FormPrincipal
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(colR + grpW + 15, rowB + grpH + 15);
        StartPosition       = FormStartPosition.CenterScreen;
        FormBorderStyle     = FormBorderStyle.FixedSingle;
        MaximizeBox         = false;
        Text                = "Clínica SePrice - Menú principal";
        Controls.Add(grpAdmin);
        Controls.Add(grpCircuitoA);
        Controls.Add(grpCircuitoB);
        Controls.Add(grpSesion);
        grpAdmin.ResumeLayout(false);
        grpCircuitoA.ResumeLayout(false);
        grpCircuitoB.ResumeLayout(false);
        grpSesion.ResumeLayout(false);
        ResumeLayout(false);
    }
}
