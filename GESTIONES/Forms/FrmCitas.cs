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
    public partial class FrmCitas : Form
    {
        private int _idCitaSeleccionada = 0;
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
        }

        private Paleta ObtenerPaleta(FrmPacientes.Tema tema)
        {
            switch (tema)
            {
                case FrmPacientes.Tema.CinnamonRoll:
                    return new Paleta { Nombre = "🍥 Cinnamon Roll", Fondo = Color.FromArgb(224, 247, 255), Texto = Color.FromArgb(70, 130, 180), Boton = Color.FromArgb(173, 216, 230), BotonHover = Color.FromArgb(135, 206, 235), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(173, 216, 230) };
                case FrmPacientes.Tema.HelloKitty:
                    return new Paleta { Nombre = "🎀 Hello Kitty", Fondo = Color.FromArgb(255, 240, 245), Texto = Color.FromArgb(180, 40, 80), Boton = Color.FromArgb(255, 105, 147), BotonHover = Color.FromArgb(220, 70, 120), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(255, 182, 193) };
                case FrmPacientes.Tema.Hombre:
                    return new Paleta { Nombre = "💙 Hombre", Fondo = Color.FromArgb(236, 240, 241), Texto = Color.FromArgb(44, 62, 80), Boton = Color.FromArgb(41, 128, 185), BotonHover = Color.FromArgb(31, 97, 141), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(41, 128, 185) };
                default:
                    return new Paleta { Nombre = "🌈 Normal (Multicolor)", Fondo = Color.FromArgb(250, 250, 252), Texto = Color.FromArgb(60, 60, 60), Boton = Color.FromArgb(100, 149, 237), BotonHover = Color.FromArgb(72, 118, 200), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(200, 220, 255) };
            }
        }

        public FrmCitas()
        {
            InitializeComponent();
            _temaActual = FrmPacientes.TemaActualGlobal;
            foreach (var btn in new[] { btnGuardar, btnCancelarCita, btnLimpiar, btnTema })
            {
                Estilos.EstilizarBoton(btn);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            Estilos.EstilizarTextBox(txtObs);
            txtObs.BackColor = Color.White;
            txtObs.BorderStyle = BorderStyle.FixedSingle;
            Estilos.EstilizarGrid(dgvCitas);
            cbHora.Items.AddRange(new object[] { "09:00", "10:00", "11:00", "12:00", "15:00", "16:00", "17:00", "18:00" });
            cbHora.SelectedIndex = 0;
            cbEstado.Items.AddRange(new object[] { "Pendiente", "Atendida", "Cancelada" });
            cbEstado.SelectedIndex = 0;
            AplicarTema(_temaActual);
            CargarPacientes();
            CargarCitas();
        }

        private void AplicarTema(FrmPacientes.Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            lblTitulo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            groupBox1.ForeColor = p.Texto;
            foreach (var lbl in new[] { label1, label2, label3, label4, label5 })
            {
                lbl.ForeColor = p.Texto;
                lbl.BackColor = Color.Transparent;
            }
            cbPaciente.BackColor = Color.White; cbPaciente.ForeColor = Color.Black;
            cbHora.BackColor = Color.White; cbHora.ForeColor = Color.Black;
            cbEstado.BackColor = Color.White; cbEstado.ForeColor = Color.Black;
            dtpFecha.CalendarForeColor = p.Texto;
            dtpFecha.CalendarTitleBackColor = p.Boton;
            dtpFecha.CalendarTitleForeColor = Color.White;
            dtpFecha.CalendarTrailingForeColor = p.Texto;
            txtObs.BackColor = Color.White; txtObs.ForeColor = Color.Black;
            foreach (var btn in new[] { btnGuardar, btnCancelarCita, btnLimpiar, btnTema })
            {
                btn.BackColor = p.Boton;
                btn.ForeColor = Color.White;
                btn.Tag = p.BotonHover;
            }
            dgvCitas.BackgroundColor = p.GridFondo;
            dgvCitas.DefaultCellStyle.BackColor = p.GridFondo;
            dgvCitas.DefaultCellStyle.ForeColor = p.GridTexto;
            dgvCitas.DefaultCellStyle.SelectionBackColor = p.GridSeleccion;
            dgvCitas.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvCitas.ColumnHeadersDefaultCellStyle.BackColor = p.Boton;
            dgvCitas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCitas.EnableHeadersVisualStyles = false;
            foreach (var btn in new[] { btnGuardar, btnCancelarCita, btnLimpiar, btnTema })
                AplicarBordesRedondeados(btn, 10);
            AplicarBordesRedondeados(dgvCitas, 12);
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            _temaActual = (FrmPacientes.Tema)(((int)_temaActual + 1) % Enum.GetValues(typeof(FrmPacientes.Tema)).Length);
            FrmPacientes.TemaActualGlobal = _temaActual;
            AplicarTema(_temaActual);
        }

        private void Boton_MouseEnter(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            if (btn.Tag is Color c) btn.BackColor = c;
        }

        private void Boton_MouseLeave(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            btn.BackColor = ObtenerPaleta(_temaActual).Boton;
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

        // ✅ FIX: IFNULL + TRIM para que NINGÚN paciente desaparezca del combo
        // ✅ FIX: seleccionar el primer ítem para que SelectedValue no sea null
        // ✅ FIX: desuscribir/suscribir evento al reasignar DataSource
        private void CargarPacientes()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    var da = new SQLiteDataAdapter(
                        @"SELECT IdPaciente,
                                 TRIM(IFNULL(Nombre,'') || ' ' || IFNULL(Apellido,'')) AS NombreCompleto
                          FROM Pacientes
                          ORDER BY Nombre, Apellido", cn);
                    var dt = new DataTable();
                    da.Fill(dt);

                    // Si algún paciente tuviera NombreCompleto vacío, lo etiquetamos
                    foreach (DataRow r in dt.Rows)
                    {
                        if (string.IsNullOrWhiteSpace(r["NombreCompleto"].ToString()))
                            r["NombreCompleto"] = "(Paciente #" + r["IdPaciente"] + ")";
                    }

                    cbPaciente.SelectedIndexChanged -= cbPaciente_SelectedIndexChanged;
                    cbPaciente.DataSource = null;
                    cbPaciente.DataSource = dt;
                    cbPaciente.DisplayMember = "NombreCompleto";
                    cbPaciente.ValueMember = "IdPaciente";

                    if (cbPaciente.Items.Count > 0)
                        cbPaciente.SelectedIndex = 0;
                    else
                        cbPaciente.SelectedIndex = -1;

                    cbPaciente.SelectedIndexChanged += cbPaciente_SelectedIndexChanged;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar pacientes: " + ex.Message); }
        }

        // ✅ FIX: handler que faltaba y que se desuscribía en el original
        private void cbPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // sin lógica: solo se mantiene para poder suscribir/desuscribir
        }

        // ✅ FIX: JOIN con IFNULL + Observacion con IFNULL para no mostrar "System.DBNull"
        private void CargarCitas()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    string query = @"SELECT c.IdCita, c.IdPaciente,
                                            TRIM(IFNULL(p.Nombre,'') || ' ' || IFNULL(p.Apellido,'')) AS Paciente,
                                            c.Fecha, c.Hora, c.Estado,
                                            IFNULL(c.Observacion,'') AS Observacion
                                     FROM Citas c
                                     INNER JOIN Pacientes p ON p.IdPaciente = c.IdPaciente
                                     ORDER BY c.Fecha DESC, c.Hora ASC";
                    var da = new SQLiteDataAdapter(query, cn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvCitas.DataSource = dt;
                    if (dgvCitas.Columns.Contains("IdCita")) dgvCitas.Columns["IdCita"].Visible = false;
                    if (dgvCitas.Columns.Contains("IdPaciente")) dgvCitas.Columns["IdPaciente"].Visible = false;

                    if (dgvCitas.Columns.Contains("Paciente")) dgvCitas.Columns["Paciente"].HeaderText = "Paciente";
                    if (dgvCitas.Columns.Contains("Fecha")) dgvCitas.Columns["Fecha"].HeaderText = "Fecha";
                    if (dgvCitas.Columns.Contains("Hora")) dgvCitas.Columns["Hora"].HeaderText = "Hora";
                    if (dgvCitas.Columns.Contains("Estado")) dgvCitas.Columns["Estado"].HeaderText = "Estado";
                    if (dgvCitas.Columns.Contains("Observacion")) dgvCitas.Columns["Observacion"].HeaderText = "Observación";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar citas: " + ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // ✅ Validación reforzada: null, DBNull o conversión inválida
            if (cbPaciente.SelectedValue == null || cbPaciente.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Por favor, seleccione un paciente.", "Atención");
                return;
            }
            int idPaciente;
            try { idPaciente = Convert.ToInt32(cbPaciente.SelectedValue); }
            catch { MessageBox.Show("El paciente seleccionado no es válido.", "Atención"); return; }

            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    SQLiteCommand cmd;
                    if (_idCitaSeleccionada == 0)
                        cmd = new SQLiteCommand(
                            "INSERT INTO Citas (IdPaciente, Fecha, Hora, Estado, Observacion) VALUES (@p, @f, @h, @e, @o)", cn);
                    else
                    {
                        cmd = new SQLiteCommand(
                            "UPDATE Citas SET IdPaciente=@p, Fecha=@f, Hora=@h, Estado=@e, Observacion=@o WHERE IdCita=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idCitaSeleccionada);
                    }
                    cmd.Parameters.AddWithValue("@p", idPaciente);
                    cmd.Parameters.AddWithValue("@f", dtpFecha.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@h", cbHora.Text);
                    cmd.Parameters.AddWithValue("@e", cbEstado.Text);
                    cmd.Parameters.AddWithValue("@o", txtObs.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Cita guardada exitosamente 🍥", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarCitas();
            }
            catch (Exception ex) { MessageBox.Show("Error al guardar la cita: " + ex.Message); }
        }

        private void btnCancelarCita_Click(object sender, EventArgs e)
        {
            if (_idCitaSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una cita de la tabla primero.", "Atención");
                return;
            }
            if (MessageBox.Show("¿Está seguro de cancelar esta cita?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var cn = Conexion.Obtener())
                    {
                        cn.Open();
                        var cmd = new SQLiteCommand("UPDATE Citas SET Estado='Cancelada' WHERE IdCita=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idCitaSeleccionada);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("La cita ha sido marcada como Cancelada.");
                    LimpiarCampos();
                    CargarCitas();
                }
                catch (Exception ex) { MessageBox.Show("Error al cancelar: " + ex.Message); }
            }
        }

        private void dgvCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCitas.CurrentRow == null) return;
            var fila = dgvCitas.CurrentRow;

            var idCitaVal = fila.Cells["IdCita"].Value;
            if (idCitaVal == null || idCitaVal == DBNull.Value) return;
            _idCitaSeleccionada = Convert.ToInt32(idCitaVal);

            // ✅ FIX: asignar SelectedValue solo si hay DataSource
            var idPacVal = fila.Cells["IdPaciente"].Value;
            if (idPacVal != null && idPacVal != DBNull.Value && cbPaciente.DataSource != null)
                cbPaciente.SelectedValue = Convert.ToInt32(idPacVal);

            DateTime fecha;
            if (DateTime.TryParse(Convert.ToString(fila.Cells["Fecha"].Value), out fecha))
                dtpFecha.Value = fecha;

            cbHora.Text = Convert.ToString(fila.Cells["Hora"].Value);
            cbEstado.Text = Convert.ToString(fila.Cells["Estado"].Value);
            txtObs.Text = Convert.ToString(fila.Cells["Observacion"].Value);
            btnGuardar.Text = "✏️ Actualizar Cita";
        }

        private void btnLimpiar_Click(object sender, EventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            _idCitaSeleccionada = 0;
            if (cbPaciente.Items.Count > 0) cbPaciente.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;
            cbHora.SelectedIndex = 0;
            cbEstado.SelectedIndex = 0;
            txtObs.Clear();
            btnGuardar.Text = "💾 Agendar Cita";
        }

        private void FrmCitas_Load(object sender, EventArgs e)
        {
            foreach (var btn in new[] { btnGuardar, btnCancelarCita, btnLimpiar, btnTema })
            {
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }
            // ✅ FIX: recargar pacientes al abrir el form (por si se agregaron nuevos)
            CargarPacientes();
            CargarCitas();
        }
    }
}