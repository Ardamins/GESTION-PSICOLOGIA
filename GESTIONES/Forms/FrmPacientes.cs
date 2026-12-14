using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GESTIONES.Clases;
using GESTIONES.Recursos;

namespace GESTIONES.Forms
{
    public partial class FrmPacientes : Form
    {
        private int _idSeleccionado = 0;

        public enum Tema { CinnamonRoll, HelloKitty, Hombre, Normal }
        public static Tema TemaActualGlobal = Tema.CinnamonRoll;
        private Tema _temaActual;

        private class Paleta
        {
            public string Nombre { get; set; }
            public Color Fondo { get; set; }
            public Color Texto { get; set; }
            public Color Boton { get; set; }
            public Color BotonHover { get; set; }
            public Color GridFondo { get; set; }
            public Color GridTexto { get; set; }
            public Color GridSeleccion { get; set; }
        }

        private Paleta ObtenerPaleta(Tema tema)
        {
            switch (tema)
            {
                case Tema.CinnamonRoll:
                    return new Paleta { Nombre = "🍥 Cinnamon Roll", Fondo = Color.FromArgb(224, 247, 255), Texto = Color.FromArgb(70, 130, 180), Boton = Color.FromArgb(173, 216, 230), BotonHover = Color.FromArgb(135, 206, 235), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(173, 216, 230) };
                case Tema.HelloKitty:
                    return new Paleta { Nombre = "🎀 Hello Kitty", Fondo = Color.FromArgb(255, 240, 245), Texto = Color.FromArgb(180, 40, 80), Boton = Color.FromArgb(255, 105, 147), BotonHover = Color.FromArgb(220, 70, 120), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(255, 182, 193) };
                case Tema.Hombre:
                    return new Paleta { Nombre = "💙 Hombre", Fondo = Color.FromArgb(236, 240, 241), Texto = Color.FromArgb(44, 62, 80), Boton = Color.FromArgb(41, 128, 185), BotonHover = Color.FromArgb(31, 97, 141), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(41, 128, 185) };
                default:
                    return new Paleta { Nombre = "🌈 Normal (Multicolor)", Fondo = Color.FromArgb(250, 250, 252), Texto = Color.FromArgb(60, 60, 60), Boton = Color.FromArgb(100, 149, 237), BotonHover = Color.FromArgb(72, 118, 200), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(200, 220, 255) };
            }
        }

        public FrmPacientes()
        {
            InitializeComponent();
            _temaActual = TemaActualGlobal;
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnBuscar, btnTema })
            {
                Estilos.EstilizarBoton(btn);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            foreach (var txt in new[] { txtNombre, txtApellido, txtDni, txtTelefono, txtEmail, txtMotivo, txtBuscar })
            {
                Estilos.EstilizarTextBox(txt);
                txt.BackColor = Color.White;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            Estilos.EstilizarGrid(dgvPacientes);
            AplicarTema(_temaActual);
            CargarPacientes();
        }

        private void AplicarTema(Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            lblTitulo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            groupBox1.ForeColor = p.Texto;
            foreach (var lbl in new[] { label1, label2, label3, label4, label5, label6 })
            {
                lbl.ForeColor = p.Texto;
                lbl.BackColor = Color.Transparent;
            }
            foreach (var txt in new[] { txtNombre, txtApellido, txtDni, txtTelefono, txtEmail, txtMotivo, txtBuscar })
            {
                txt.BackColor = Color.White;
                txt.ForeColor = Color.Black;
            }
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnBuscar, btnTema })
            {
                btn.BackColor = p.Boton;
                btn.ForeColor = Color.White;
                btn.Tag = p.BotonHover;
            }
            dgvPacientes.BackgroundColor = p.GridFondo;
            dgvPacientes.DefaultCellStyle.BackColor = p.GridFondo;
            dgvPacientes.DefaultCellStyle.ForeColor = p.GridTexto;
            dgvPacientes.DefaultCellStyle.SelectionBackColor = p.GridSeleccion;
            dgvPacientes.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPacientes.ColumnHeadersDefaultCellStyle.BackColor = p.Boton;
            dgvPacientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPacientes.EnableHeadersVisualStyles = false;
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnBuscar, btnTema })
                AplicarBordesRedondeados(btn, 10);
            AplicarBordesRedondeados(dgvPacientes, 12);
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            _temaActual = (Tema)(((int)_temaActual + 1) % Enum.GetValues(typeof(Tema)).Length);
            TemaActualGlobal = _temaActual;
            AplicarTema(_temaActual);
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

        private void AplicarBordesRedondeados(Control control, int radio)
        {
            if (control.Width <= radio * 2 || control.Height <= radio * 2) return;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, control.Height - radio, radio, radio, 90, 90);
            path.CloseAllFigures();
            control.Region = new Region(path);
        }

        private void CargarPacientes(string filtro = "")
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    string query = @"SELECT IdPaciente,
                                            IFNULL(Nombre,'')   AS Nombre,
                                            IFNULL(Apellido,'') AS Apellido,
                                            IFNULL(Dni,'')      AS Dni,
                                            IFNULL(Telefono,'') AS Telefono,
                                            IFNULL(Email,'')    AS Email,
                                            IFNULL(MotivoConsulta,'') AS MotivoConsulta
                                     FROM Pacientes
                                     WHERE (@filtro = '' 
                                            OR Nombre   LIKE @patron
                                            OR Apellido LIKE @patron
                                            OR Dni      LIKE @patron)
                                     ORDER BY Nombre, Apellido";
                    var da = new SQLiteDataAdapter(query, cn);
                    da.SelectCommand.Parameters.AddWithValue("@filtro", filtro ?? "");
                    da.SelectCommand.Parameters.AddWithValue("@patron", "%" + (filtro ?? "") + "%");
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPacientes.DataSource = dt;
                    if (dgvPacientes.Columns.Contains("IdPaciente"))
                        dgvPacientes.Columns["IdPaciente"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void GuardarPaciente()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("El Nombre y Apellido son obligatorios.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    SQLiteCommand cmd;
                    if (_idSeleccionado == 0)
                    {
                        cmd = new SQLiteCommand(@"INSERT INTO Pacientes (Nombre, Apellido, Dni, Telefono, Email, MotivoConsulta)
                                                  VALUES (@n, @a, @d, @t, @e, @m)", cn);
                    }
                    else
                    {
                        cmd = new SQLiteCommand(@"UPDATE Pacientes
                                                  SET Nombre=@n, Apellido=@a, Dni=@d,
                                                      Telefono=@t, Email=@e, MotivoConsulta=@m
                                                  WHERE IdPaciente=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idSeleccionado);
                    }
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", txtApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDni.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtMotivo.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Paciente guardado con éxito 🍥", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPacientes();
            }
            catch (Exception ex) { MessageBox.Show("Error al guardar: " + ex.Message); }
        }

        private void EliminarPaciente()
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un paciente de la lista primero.", "Atención");
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este paciente? Se borrarán también sus citas y pagos.",
                                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var cn = Conexion.Obtener())
                    {
                        cn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Pacientes WHERE IdPaciente=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idSeleccionado);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Paciente eliminado.");
                    LimpiarCampos();
                    CargarPacientes();
                }
                catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e) => GuardarPaciente();
        private void btnEliminar_Click(object sender, EventArgs e) => EliminarPaciente();
        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();
        private void btnBuscar_Click(object sender, EventArgs e) => CargarPacientes(txtBuscar.Text.Trim());

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPacientes.CurrentRow == null) return;
            var fila = dgvPacientes.CurrentRow;
            _idSeleccionado = Convert.ToInt32(fila.Cells["IdPaciente"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value?.ToString();
            txtDni.Text = fila.Cells["Dni"].Value?.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
            txtEmail.Text = fila.Cells["Email"].Value?.ToString();
            txtMotivo.Text = fila.Cells["MotivoConsulta"].Value?.ToString();
            btnGuardar.Text = "✏️ Actualizar";
        }

        private void LimpiarCampos()
        {
            _idSeleccionado = 0;
            txtNombre.Clear(); txtApellido.Clear(); txtDni.Clear();
            txtTelefono.Clear(); txtEmail.Clear(); txtMotivo.Clear();
            btnGuardar.Text = "💾 Guardar";
            txtNombre.Focus();
        }

        private void FrmPacientes_Load(object sender, EventArgs e)
        {
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnBuscar, btnTema })
            {
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }
        }
    }
}