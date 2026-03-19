namespace Sivar_Library_pro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.tcMain = new System.Windows.Forms.TabControl();
            this.tabLibros = new System.Windows.Forms.TabPage() { Text = "Libros" };
            this.tabUsuarios = new System.Windows.Forms.TabPage() { Text = "Usuarios" };
            this.tabPrestamos = new System.Windows.Forms.TabPage() { Text = "Prestamos" };
            this.tabValidaciones = new System.Windows.Forms.TabPage() { Text = "Logs" };
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.dgvValidaciones = new System.Windows.Forms.DataGridView();
            this.btnCrearLibro = new System.Windows.Forms.Button();
            this.btnLeerLibro = new System.Windows.Forms.Button();
            this.btnEditarLibro = new System.Windows.Forms.Button();
            this.btnDelLibro = new System.Windows.Forms.Button();
            this.btnCrearUser = new System.Windows.Forms.Button();
            this.btnDelUser = new System.Windows.Forms.Button();
            this.btnCrearPrestamo = new System.Windows.Forms.Button();
            this.btnDevolucion = new System.Windows.Forms.Button();
            this.chartStats = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pbProgreso = new System.Windows.Forms.ProgressBar();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.btnRefrescar = new System.Windows.Forms.Button();

            // HEADER
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top; this.pnlTop.Height = 100;
            this.lblLogo.Text = "Sivar Library pro"; this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Location = new System.Drawing.Point(20, 20); this.lblLogo.AutoSize = true;
            this.pnlTop.Controls.Add(lblLogo);

            this.tcMain.Location = new System.Drawing.Point(20, 120); this.tcMain.Size = new System.Drawing.Size(650, 500);
            this.tcMain.Controls.AddRange(new System.Windows.Forms.Control[] { tabLibros, tabUsuarios, tabPrestamos, tabValidaciones });

            // BOTONES LIBROS
            this.dgvLibros.Size = new System.Drawing.Size(620, 350);
            ConfigurarBoton(btnCrearLibro, "CREAR", 10, 380, System.Drawing.Color.Blue);
            ConfigurarBoton(btnLeerLibro, "LEER", 120, 380, System.Drawing.Color.Gray);
            ConfigurarBoton(btnEditarLibro, "EDITAR", 230, 380, System.Drawing.Color.Orange);
            ConfigurarBoton(btnDelLibro, "ELIMINAR", 340, 380, System.Drawing.Color.Red);
            this.tabLibros.Controls.AddRange(new System.Windows.Forms.Control[] { dgvLibros, btnCrearLibro, btnLeerLibro, btnEditarLibro, btnDelLibro });

            // BOTONES USUARIOS
            this.dgvUsuarios.Size = new System.Drawing.Size(620, 350);
            ConfigurarBoton(btnCrearUser, "NUEVO", 10, 380, System.Drawing.Color.Blue);
            ConfigurarBoton(btnDelUser, "ELIMINAR", 120, 380, System.Drawing.Color.Red);
            this.tabUsuarios.Controls.AddRange(new System.Windows.Forms.Control[] { dgvUsuarios, btnCrearUser, btnDelUser });

            // PRESTAMOS
            this.dgvPrestamos.Size = new System.Drawing.Size(620, 350);
            ConfigurarBoton(btnCrearPrestamo, "PRESTAR", 10, 380, System.Drawing.Color.DarkBlue);
            ConfigurarBoton(btnDevolucion, "DEVOLVER", 120, 380, System.Drawing.Color.Green);
            this.tabPrestamos.Controls.AddRange(new System.Windows.Forms.Control[] { dgvPrestamos, btnCrearPrestamo, btnDevolucion });

            // LOGS
            this.dgvValidaciones.Size = new System.Drawing.Size(620, 450);
            this.dgvValidaciones.Columns.Add("H", "Hora"); this.dgvValidaciones.Columns.Add("L", "Log");
            this.tabValidaciones.Controls.Add(dgvValidaciones);

            // DERECHA
            this.chartStats.Location = new System.Drawing.Point(700, 120); this.chartStats.Size = new System.Drawing.Size(450, 350);
            this.chartStats.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea());
            this.pbProgreso.Location = new System.Drawing.Point(700, 490); this.pbProgreso.Size = new System.Drawing.Size(350, 20);
            this.lblPorcentaje.Location = new System.Drawing.Point(1060, 490); this.lblPorcentaje.Text = "0%";
            ConfigurarBoton(btnRefrescar, "REFRESCAR", 700, 520, System.Drawing.Color.Navy);

            this.Controls.AddRange(new System.Windows.Forms.Control[] { pnlTop, tcMain, chartStats, pbProgreso, lblPorcentaje, btnRefrescar });

            // EVENTOS
            this.btnCrearLibro.Click += btnCrearLibro_Click;
            this.btnLeerLibro.Click += btnLeerLibro_Click;
            this.btnEditarLibro.Click += btnEditarLibro_Click;
            this.btnDelLibro.Click += btnDelLibro_Click;
            this.btnCrearUser.Click += btnCrearUser_Click;
            this.btnDelUser.Click += btnDelUser_Click;
            this.btnCrearPrestamo.Click += btnCrearPrestamo_Click;
            this.btnDevolucion.Click += btnDevolucion_Click;
            this.btnRefrescar.Click += btnRefrescar_Click;
        }

        private System.Windows.Forms.Panel pnlTop; private System.Windows.Forms.Label lblLogo, lblPorcentaje;
        private System.Windows.Forms.TabControl tcMain; private System.Windows.Forms.TabPage tabLibros, tabUsuarios, tabPrestamos, tabValidaciones;
        private System.Windows.Forms.DataGridView dgvLibros, dgvUsuarios, dgvPrestamos, dgvValidaciones;
        private System.Windows.Forms.Button btnCrearLibro, btnLeerLibro, btnEditarLibro, btnDelLibro, btnCrearUser, btnDelUser, btnCrearPrestamo, btnDevolucion, btnRefrescar;
        private System.Windows.Forms.ProgressBar pbProgreso; private System.Windows.Forms.DataVisualization.Charting.Chart chartStats;
    }
}