using System;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GESTIONES.Clases;
using GESTIONES.Recursos;

namespace GESTIONES.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly Color colorCeleste = Color.FromArgb(173, 216, 230);
        private readonly Color colorCelesteFuerte = Color.FromArgb(135, 206, 235);
        private readonly Color colorBlanco = Color.White;
        private float anguloGradiente = 0f;
        private float desplazamiento = 0f;

        public FrmLogin()
        {
            InitializeComponent();
            Estilos.EstilizarTextBox(txtUsuario);
            Estilos.EstilizarTextBox(txtClave);
            txtUsuario.BackColor = colorBlanco;
            txtClave.BackColor = colorBlanco;
            btnIngresar.BackColor = colorCeleste;
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.MouseEnter += (s, e) => { btnIngresar.BackColor = colorCelesteFuerte; };
            btnIngresar.MouseLeave += (s, e) => { btnIngresar.BackColor = colorCeleste; };
            AplicarBordesRedondeados(btnIngresar, 12);
            AplicarBordesRedondeados(txtUsuario, 8);
            AplicarBordesRedondeados(txtClave, 8);
            this.DoubleBuffered = true;
        }

        private void FrmLogin_Load(object sender, EventArgs e) { timerAnimacion.Start(); }

        private void timerAnimacion_Tick(object sender, EventArgs e)
        {
            desplazamiento += 0.5f; if (desplazamiento >= 360f) desplazamiento = 0f;
            anguloGradiente += 2f; if (anguloGradiente >= 360f) anguloGradiente = 0f;
            panelFondo.Invalidate();
        }

        private void panelFondo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float t = (float)(Math.Sin(desplazamiento * Math.PI / 180.0) * 0.5 + 0.5);
            Color colorIzq = InterpolarColor(colorCeleste, colorBlanco, t);
            Color colorDer = InterpolarColor(colorBlanco, colorCeleste, t);
            using (LinearGradientBrush brush = new LinearGradientBrush(panelFondo.ClientRectangle, colorIzq, colorDer, anguloGradiente))
            {
                ColorBlend blend = new ColorBlend();
                blend.Colors = new Color[]
                {
                    InterpolarColor(colorCeleste, colorBlanco, t),
                    colorBlanco,
                    InterpolarColor(colorBlanco, colorCeleste, 1 - t)
                };
                blend.Positions = new float[] { 0f, 0.5f, 1f };
                brush.InterpolationColors = blend;
                g.FillRectangle(brush, panelFondo.ClientRectangle);
            }
            using (Pen pen = new Pen(colorCelesteFuerte, 2))
                g.DrawLine(pen, 0, panelFondo.Height - 1, panelFondo.Width, panelFondo.Height - 1);
        }

        private Color InterpolarColor(Color colorA, Color colorB, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            int r = (int)(colorA.R + (colorB.R - colorA.R) * t);
            int g = (int)(colorA.G + (colorB.G - colorA.G) * t);
            int b = (int)(colorA.B + (colorB.B - colorA.B) * t);
            return Color.FromArgb(r, g, b);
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

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                lblError.Text = "Por favor, complete todos los campos.";
                return;
            }
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @u AND Clave = @c";
                    var cmd = new SQLiteCommand(query, cn);
                    cmd.Parameters.AddWithValue("@u", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@c", txtClave.Text.Trim());
                    int resultado = Convert.ToInt32(cmd.ExecuteScalar());
                    if (resultado > 0)
                    {
                        timerAnimacion.Stop();
                        Hide();
                        new FrmDashboard(txtUsuario.Text.Trim()).ShowDialog();
                        Close();
                    }
                    else
                    {
                        lblError.Text = "Usuario o contraseña incorrectos.";
                        txtClave.Clear();
                        txtClave.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión a la base de datos:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e) { }
        private void lblSubtitulo_Click(object sender, EventArgs e) { }
        private void lblUsuario_Click(object sender, EventArgs e) { }
        private void txtUsuario_TextChanged(object sender, EventArgs e) { }
        private void lblClave_Click(object sender, EventArgs e) { }
        private void txtClave_TextChanged(object sender, EventArgs e) { }
        private void lblError_Click(object sender, EventArgs e) { }
    }
}