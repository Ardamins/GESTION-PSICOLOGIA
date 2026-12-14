using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GESTIONES.Clases;
using GESTIONES.Recursos;

namespace GESTIONES.Forms
{
    public partial class FrmDashboard : Form
    {
        private string _usuarioLogueado;
        private FrmPacientes.Tema _temaActual;

        private class Paleta
        {
            public string Nombre { get; set; }
            public Color Sidebar { get; set; }
            public Color Fondo { get; set; }
            public Color Texto { get; set; }
            public Color Acento { get; set; }
            public Color Boton { get; set; }
            public Color BotonHover { get; set; }
            public Color Card { get; set; }
            public Color CardTexto { get; set; }
            public Color CardValor { get; set; }
        }

        private Paleta ObtenerPaleta(FrmPacientes.Tema tema)
        {
            switch (tema)
            {
                case FrmPacientes.Tema.CinnamonRoll:
                    return new Paleta
                    {
                        Nombre = "🍥 Cinnamon Roll",
                        Sidebar = Color.White,
                        Fondo = Color.FromArgb(224, 247, 255),
                        Texto = Color.FromArgb(70, 130, 180),
                        Acento = Color.FromArgb(135, 206, 235),
                        Boton = Color.FromArgb(173, 216, 230),
                        BotonHover = Color.FromArgb(135, 206, 235),
                        Card = Color.White,
                        CardTexto = Color.FromArgb(70, 130, 180),
                        CardValor = Color.FromArgb(135, 206, 235)
                    };
                case FrmPacientes.Tema.HelloKitty:
                    return new Paleta
                    {
                        Nombre = "🎀 Hello Kitty",
                        Sidebar = Color.FromArgb(255, 182, 193),
                        Fondo = Color.FromArgb(255, 240, 245),
                        Texto = Color.FromArgb(180, 40, 80),
                        Acento = Color.FromArgb(255, 105, 147),
                        Boton = Color.FromArgb(255, 105, 147),
                        BotonHover = Color.FromArgb(220, 70, 120),
                        Card = Color.White,
                        CardTexto = Color.FromArgb(180, 40, 80),
                        CardValor = Color.FromArgb(255, 105, 147)
                    };
                case FrmPacientes.Tema.Hombre:
                    return new Paleta
                    {
                        Nombre = "💙 Hombre",
                        Sidebar = Color.FromArgb(52, 73, 94),
                        Fondo = Color.FromArgb(236, 240, 241),
                        Texto = Color.FromArgb(44, 62, 80),
                        Acento = Color.FromArgb(41, 128, 185),
                        Boton = Color.FromArgb(41, 128, 185),
                        BotonHover = Color.FromArgb(31, 97, 141),
                        Card = Color.White,
                        CardTexto = Color.FromArgb(44, 62, 80),
                        CardValor = Color.FromArgb(41, 128, 185)
                    };
                default:
                    return new Paleta
                    {
                        Nombre = "🌈 Normal (Multicolor)",
                        Sidebar = Color.FromArgb(245, 245, 245),
                        Fondo = Color.FromArgb(250, 250, 252),
                        Texto = Color.FromArgb(60, 60, 60),
                        Acento = Color.FromArgb(100, 149, 237),
                        Boton = Color.FromArgb(100, 149, 237),
                        BotonHover = Color.FromArgb(72, 118, 200),
                        Card = Color.White,
                        CardTexto = Color.FromArgb(60, 60, 60),
                        CardValor = Color.FromArgb(100, 149, 237)
                    };
            }
        }

        public FrmDashboard(string usuario)
        {
            InitializeComponent();
            _usuarioLogueado = usuario;
            _temaActual = FrmPacientes.TemaActualGlobal;

            lblBienvenida.Text = $"¡Hola, {_usuarioLogueado}! 🍥   {DateTime.Now:dd/MM/yyyy}";

            foreach (var btn in new[] { btnPacientes, btnCitas, btnExpedientes, btnPagos, btnReportes, btnTema, btnSalir })
            {
                Estilos.EstilizarBoton(btn);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(15, 0, 0, 0);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }

            AplicarBordesRedondeados(card1, 15);
            AplicarBordesRedondeados(card2, 15);
            AplicarBordesRedondeados(card3, 15);

            AplicarTema(_temaActual);
            CargarEstadisticas();
        }

        private void AplicarTema(FrmPacientes.Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            panelSidebar.BackColor = p.Sidebar;
            lblLogo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            lblBienvenida.ForeColor = p.Texto;

            foreach (var btn in new[] { btnPacientes, btnCitas, btnExpedientes, btnPagos, btnReportes, btnTema, btnSalir })
            {
                btn.BackColor = p.Boton;
                btn.ForeColor = Color.White;
                btn.Tag = p.BotonHover;
            }

            foreach (var card in new[] { card1, card2, card3 })
                card.BackColor = p.Card;

            lblCard1Titulo.ForeColor = p.CardTexto;
            lblCard2Titulo.ForeColor = p.CardTexto;
            lblCard3Titulo.ForeColor = p.CardTexto;
            lblCard1Valor.ForeColor = p.CardValor;
            lblCard2Valor.ForeColor = p.CardValor;
            lblCard3Valor.ForeColor = p.CardValor;
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            _temaActual = (FrmPacientes.Tema)(((int)_temaActual + 1) % Enum.GetValues(typeof(FrmPacientes.Tema)).Length);
            FrmPacientes.TemaActualGlobal = _temaActual;
            AplicarTema(_temaActual);
            var p = ObtenerPaleta(_temaActual);
            lblBienvenida.Text = $"¡Hola, {_usuarioLogueado}! 🍥   {DateTime.Now:dd/MM/yyyy}   — Tema: {p.Nombre}";
        }

        private void Boton_MouseEnter(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (btn.Tag is Color hoverColor) btn.BackColor = hoverColor;
        }

        private void Boton_MouseLeave(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var p = ObtenerPaleta(_temaActual);
            btn.BackColor = p.Boton;
        }

        private void CargarEstadisticas()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();

                    var cmd1 = new SQLiteCommand("SELECT COUNT(*) FROM Pacientes", cn);
                    lblCard1Valor.Text = cmd1.ExecuteScalar().ToString();

                    var cmd2 = new SQLiteCommand("SELECT COUNT(*) FROM Citas WHERE Fecha = date('now')", cn);
                    lblCard2Valor.Text = cmd2.ExecuteScalar().ToString();

                    var cmd3 = new SQLiteCommand(@"SELECT IFNULL(SUM(Monto), 0) FROM Pagos 
                        WHERE strftime('%Y', Fecha) = strftime('%Y', 'now') 
                          AND strftime('%m', Fecha) = strftime('%m', 'now')", cn);
                    decimal ingresos = Convert.ToDecimal(cmd3.ExecuteScalar());
                    lblCard3Valor.Text = "S/. " + ingresos.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estadísticas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AplicarBordesRedondeados(Control control, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, control.Height - radio, radio, radio, 90, 90);
            path.CloseAllFigures();
            control.Region = new Region(path);
        }

        private void btnPacientes_Click(object sender, EventArgs e) { new FrmPacientes().ShowDialog(); CargarEstadisticas(); }
        private void btnCitas_Click(object sender, EventArgs e) { new FrmCitas().ShowDialog(); CargarEstadisticas(); }
        private void btnExpedientes_Click(object sender, EventArgs e) { new FrmExpedientes().ShowDialog(); CargarEstadisticas(); }
        private void btnPagos_Click(object sender, EventArgs e) { new FrmPagos().ShowDialog(); CargarEstadisticas(); }
        private void btnReportes_Click(object sender, EventArgs e) { new FrmReportes().ShowDialog(); CargarEstadisticas(); }
        private void btnSalir_Click(object sender, EventArgs e) { this.Close(); }
    }
}