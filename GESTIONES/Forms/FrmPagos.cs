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
    public partial class FrmPagos : Form
    {
        private int _idPagoSeleccionado = 0;
        private FrmPacientes.Tema _temaActual;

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
            public Color TotalColor { get; set; }
        }

        private Paleta ObtenerPaleta(FrmPacientes.Tema tema)
        {
            switch (tema)
            {
                case FrmPacientes.Tema.CinnamonRoll:
                    return new Paleta { Nombre = "🍥 Cinnamon Roll", Fondo = Color.FromArgb(224, 247, 255), Texto = Color.FromArgb(70, 130, 180), Boton = Color.FromArgb(173, 216, 230), BotonHover = Color.FromArgb(135, 206, 235), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(173, 216, 230), TotalColor = Color.FromArgb(135, 206, 235) };
                case FrmPacientes.Tema.HelloKitty:
                    return new Paleta { Nombre = "🎀 Hello Kitty", Fondo = Color.FromArgb(255, 240, 245), Texto = Color.FromArgb(180, 40, 80), Boton = Color.FromArgb(255, 105, 147), BotonHover = Color.FromArgb(220, 70, 120), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(255, 182, 193), TotalColor = Color.FromArgb(255, 105, 147) };
                case FrmPacientes.Tema.Hombre:
                    return new Paleta { Nombre = "💙 Hombre", Fondo = Color.FromArgb(236, 240, 241), Texto = Color.FromArgb(44, 62, 80), Boton = Color.FromArgb(41, 128, 185), BotonHover = Color.FromArgb(31, 97, 141), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(41, 128, 185), TotalColor = Color.FromArgb(41, 128, 185) };
                default:
                    return new Paleta { Nombre = "🌈 Normal (Multicolor)", Fondo = Color.FromArgb(250, 250, 252), Texto = Color.FromArgb(60, 60, 60), Boton = Color.FromArgb(100, 149, 237), BotonHover = Color.FromArgb(72, 118, 200), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(200, 220, 255), TotalColor = Color.FromArgb(100, 149, 237) };
            }
        }

        public FrmPagos()
        {
            InitializeComponent();
            _temaActual = FrmPacientes.TemaActualGlobal;
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnTema })
            {
                Estilos.EstilizarBoton(btn);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            Estilos.EstilizarTextBox(txtConcepto);
            txtConcepto.BackColor = Color.White;
            txtConcepto.BorderStyle = BorderStyle.FixedSingle;
            Estilos.EstilizarGrid(dgvPagos);
            cbMetodo.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Transferencia", "Yape/Plin" });
            cbMetodo.SelectedIndex = 0;
            AplicarTema(_temaActual);
            CargarPacientes();
            CargarPagos();
        }

        private void AplicarTema(FrmPacientes.Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            lblTitulo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            groupBox1.ForeColor = p.Texto;
            foreach (var lbl in new[] { label1, label2, label3, label4, label5 }) { lbl.ForeColor = p.Texto; lbl.BackColor = Color.Transparent; }
            txtConcepto.BackColor = Color.White; txtConcepto.ForeColor = Color.Black;
            cbPaciente.BackColor = Color.White; cbMetodo.BackColor = Color.White;
            numMonto.BackColor = Color.White;
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnTema }) { btn.BackColor = p.Boton; btn.ForeColor = Color.White; btn.Tag = p.BotonHover; }
            lblTotal.ForeColor = p.TotalColor;
            dgvPagos.BackgroundColor = p.GridFondo;
            dgvPagos.DefaultCellStyle.BackColor = p.GridFondo;
            dgvPagos.DefaultCellStyle.ForeColor = p.GridTexto;
            dgvPagos.DefaultCellStyle.SelectionBackColor = p.GridSeleccion;
            dgvPagos.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPagos.ColumnHeadersDefaultCellStyle.BackColor = p.Boton;
            dgvPagos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPagos.EnableHeadersVisualStyles = false;
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnTema }) AplicarBordesRedondeados(btn, 10);
            AplicarBordesRedondeados(dgvPagos, 12);
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            _temaActual = (FrmPacientes.Tema)(((int)_temaActual + 1) % Enum.GetValues(typeof(FrmPacientes.Tema)).Length);
            FrmPacientes.TemaActualGlobal = _temaActual;
            AplicarTema(_temaActual);
        }

        private void Boton_MouseEnter(object sender, EventArgs e) { var btn = (Button)sender; if (btn.Tag is Color c) btn.BackColor = c; }
        private void Boton_MouseLeave(object sender, EventArgs e) { var btn = (Button)sender; btn.BackColor = ObtenerPaleta(_temaActual).Boton; }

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

        private void CargarPacientes()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    // SQLite concatena con ||  (el + es suma matemática)
                    var da = new SQLiteDataAdapter(
                        "SELECT IdPaciente, Nombre || ' ' || Apellido AS NombreCompleto FROM Pacientes ORDER BY Nombre", cn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cbPaciente.DataSource = dt;
                    cbPaciente.DisplayMember = "NombreCompleto";
                    cbPaciente.ValueMember = "IdPaciente";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar pacientes: " + ex.Message); }
        }

        private void CargarPagos()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    string query = @"SELECT p.IdPago, p.IdPaciente,
                                            pa.Nombre || ' ' || pa.Apellido AS Paciente,
                                            p.Fecha, p.Monto, p.Metodo, p.Concepto
                                     FROM Pagos p
                                     INNER JOIN Pacientes pa ON pa.IdPaciente = p.IdPaciente
                                     ORDER BY p.Fecha DESC, p.IdPago DESC";
                    var da = new SQLiteDataAdapter(query, cn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvPagos.DataSource = dt;
                    if (dgvPagos.Columns.Contains("IdPago")) dgvPagos.Columns["IdPago"].Visible = false;
                    if (dgvPagos.Columns.Contains("IdPaciente")) dgvPagos.Columns["IdPaciente"].Visible = false;
                    if (dgvPagos.Columns.Contains("Monto"))
                        dgvPagos.Columns["Monto"].DefaultCellStyle.Format = "'S/.' #,##0.00";
                    decimal total = 0;
                    foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["Monto"]);
                    lblTotal.Text = "Total Mostrado: S/. " + total.ToString("N2");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar pagos: " + ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbPaciente.SelectedValue == null || numMonto.Value <= 0) { MessageBox.Show("Seleccione un paciente y un monto mayor a 0.", "Atención"); return; }
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Pagos (IdPaciente, Fecha, Monto, Metodo, Concepto) VALUES (@p, @f, @m, @me, @c)", cn);
                    cmd.Parameters.AddWithValue("@p", Convert.ToInt32(cbPaciente.SelectedValue));
                    cmd.Parameters.AddWithValue("@f", dtpFecha.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@m", Convert.ToDouble(numMonto.Value));
                    cmd.Parameters.AddWithValue("@me", cbMetodo.Text);
                    cmd.Parameters.AddWithValue("@c", txtConcepto.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Pago registrado exitosamente 🍥", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarPagos();
            }
            catch (Exception ex) { MessageBox.Show("Error al registrar pago: " + ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idPagoSeleccionado == 0) { MessageBox.Show("Seleccione un pago de la tabla primero.", "Atención"); return; }
            if (MessageBox.Show("¿Está seguro de eliminar este registro de pago?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var cn = Conexion.Obtener())
                    {
                        cn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Pagos WHERE IdPago=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idPagoSeleccionado);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Pago eliminado.");
                    LimpiarCampos();
                    CargarPagos();
                }
                catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
            }
        }

        private void dgvPagos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPagos.CurrentRow == null) return;
            var fila = dgvPagos.CurrentRow;

            _idPagoSeleccionado = Convert.ToInt32(fila.Cells["IdPago"].Value);
            cbPaciente.SelectedValue = Convert.ToInt32(fila.Cells["IdPaciente"].Value);

            DateTime fecha;
            if (DateTime.TryParse(Convert.ToString(fila.Cells["Fecha"].Value), out fecha))
                dtpFecha.Value = fecha;

            decimal monto = Convert.ToDecimal(fila.Cells["Monto"].Value);
            numMonto.Value = Math.Min(Math.Max(monto, numMonto.Minimum), numMonto.Maximum);

            cbMetodo.Text = Convert.ToString(fila.Cells["Metodo"].Value);
            txtConcepto.Text = Convert.ToString(fila.Cells["Concepto"].Value);
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            _idPagoSeleccionado = 0;
            if (cbPaciente.Items.Count > 0) cbPaciente.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;
            numMonto.Value = 0;
            cbMetodo.SelectedIndex = 0;
            txtConcepto.Clear();
            cbPaciente.Focus();
        }

        private void FrmPagos_Load(object sender, EventArgs e)
        {
            foreach (var btn in new[] { btnGuardar, btnEliminar, btnLimpiar, btnTema })
            {
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }
        }
    }
}