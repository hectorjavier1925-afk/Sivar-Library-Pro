using Sivar_Library_pro;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Sivar_Library_pro
{
    public partial class Form1 : Form
    {
        List<Libro> listaLibros = new List<Libro>();
        List<Usuario> listaUsuarios = new List<Usuario>();
        List<Prestamo> listaPrestamos = new List<Prestamo>();

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            CargarDatosDemo();
            ActualizarTablas();
        }

        private void CargarDatosDemo()
        {
            listaLibros.Add(new Libro { Id = 1, Nombre = "Cien Anos de Soledad", Autor = "Gabo", Genero = "Realismo Magico", Anio = 1967, CantidadPrestamos = 45 });
            listaLibros.Add(new Libro { Id = 2, Nombre = "1984", Autor = "George Orwell", Genero = "Distopia", Anio = 1949, CantidadPrestamos = 32 });
            listaUsuarios.Add(new Usuario { Id = 1, Nombre = "Hector Javier", DUI = "01234567-8" });
        }

        private void ActualizarTablas()
        {
            dgvLibros.DataSource = null; dgvLibros.DataSource = listaLibros;
            dgvUsuarios.DataSource = null; dgvUsuarios.DataSource = listaUsuarios;
            dgvPrestamos.DataSource = null; dgvPrestamos.DataSource = listaPrestamos;
        }

        private void RegistrarLog(string msg)
        {
            if (dgvValidaciones.InvokeRequired) { dgvValidaciones.Invoke(new Action(() => RegistrarLog(msg))); return; }
            dgvValidaciones.Rows.Add(DateTime.Now.ToString("HH:mm:ss"), msg);
        }

        // --- BOTONES LIBROS ---
        private void btnCrearLibro_Click(object sender, EventArgs e)
        {
            listaLibros.Add(new Libro { Id = listaLibros.Count + 1, Nombre = "Nuevo", Autor = "Autor", Genero = "Genero", Anio = 2026, CantidadPrestamos = 0 });
            ActualizarTablas();
            RegistrarLog("Libro Creado");
        }

        private void btnLeerLibro_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                var l = (Libro)dgvLibros.CurrentRow.DataBoundItem;
                MessageBox.Show($"Libro: {l.Nombre}\nAutor: {l.Autor}\nGenero: {l.Genero}");
            }
        }

        private void btnEditarLibro_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                var l = (Libro)dgvLibros.CurrentRow.DataBoundItem;
                l.Nombre += " (Editado)";
                ActualizarTablas();
                RegistrarLog("Libro Editado");
            }
        }

        private void btnDelLibro_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null) { listaLibros.RemoveAt(dgvLibros.CurrentRow.Index); ActualizarTablas(); RegistrarLog("Libro Eliminado"); }
        }

        // --- BOTONES USUARIOS ---
        private void btnCrearUser_Click(object sender, EventArgs e)
        {
            listaUsuarios.Add(new Usuario { Id = listaUsuarios.Count + 1, Nombre = "Nuevo", DUI = "0000-0" });
            ActualizarTablas();
            RegistrarLog("Usuario Creado");
        }

        private void btnDelUser_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow != null) { listaUsuarios.RemoveAt(dgvUsuarios.CurrentRow.Index); ActualizarTablas(); RegistrarLog("Usuario Eliminado"); }
        }

        // --- PRESTAMOS ---
        private void btnCrearPrestamo_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null && dgvUsuarios.CurrentRow != null)
            {
                var l = (Libro)dgvLibros.CurrentRow.DataBoundItem;
                var u = (Usuario)dgvUsuarios.CurrentRow.DataBoundItem;
                listaPrestamos.Add(new Prestamo { LibroNombre = l.Nombre, UsuarioNombre = u.Nombre, Fecha = DateTime.Now.ToShortDateString(), Estado = "Activo" });
                l.CantidadPrestamos++;
                ActualizarTablas();
                RegistrarLog("Prestamo Exitoso");
            }
        }

        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow != null)
            {
                ((Prestamo)dgvPrestamos.CurrentRow.DataBoundItem).Estado = "Devuelto";
                ActualizarTablas();
                RegistrarLog("Devolucion Exitosa");
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            btnRefrescar.Enabled = false;
            pbProgreso.Value = 0;
            Timer t = new Timer { Interval = 20 };
            t.Tick += (s, ev) => {
                if (pbProgreso.Value < 100) { pbProgreso.Value += 5; lblPorcentaje.Text = pbProgreso.Value.ToString() + "%"; }
                else { t.Stop(); ActualizarGrafica(); btnRefrescar.Enabled = true; }
            };
            t.Start();
        }

        private void ActualizarGrafica()
        {
            chartStats.Series.Clear();
            var serie = chartStats.Series.Add("Top");
            foreach (var l in listaLibros.OrderByDescending(x => x.CantidadPrestamos).Take(5))
                serie.Points.AddXY(l.Nombre, l.CantidadPrestamos);
        }

        public void ConfigurarBoton(Button b, string t, int x, int y, Color c)
        {
            b.Text = t; b.Location = new Point(x, y); b.Size = new Size(100, 35);
            b.BackColor = c; b.ForeColor = Color.White; b.FlatStyle = FlatStyle.Flat;
            b.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        }
    }
}