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
    public partial class FrmExpedientes : Form
    {
        private int _idExpedienteSeleccionado = 0;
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
            public Color RichTexto { get; set; }
        }

        private Paleta ObtenerPaleta(FrmPacientes.Tema tema)
        {
            switch (tema)
            {
                case FrmPacientes.Tema.CinnamonRoll:
                    return new Paleta { Nombre = "🍥 Cinnamon Roll", Fondo = Color.FromArgb(224, 247, 255), Texto = Color.FromArgb(70, 130, 180), Boton = Color.FromArgb(173, 216, 230), BotonHover = Color.FromArgb(135, 206, 235), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(173, 216, 230), RichTexto = Color.FromArgb(60, 60, 60) };
                case FrmPacientes.Tema.HelloKitty:
                    return new Paleta { Nombre = "🎀 Hello Kitty", Fondo = Color.FromArgb(255, 240, 245), Texto = Color.FromArgb(180, 40, 80), Boton = Color.FromArgb(255, 105, 147), BotonHover = Color.FromArgb(220, 70, 120), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(255, 182, 193), RichTexto = Color.FromArgb(60, 60, 60) };
                case FrmPacientes.Tema.Hombre:
                    return new Paleta { Nombre = "💙 Hombre", Fondo = Color.FromArgb(236, 240, 241), Texto = Color.FromArgb(44, 62, 80), Boton = Color.FromArgb(41, 128, 185), BotonHover = Color.FromArgb(31, 97, 141), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(41, 128, 185), RichTexto = Color.FromArgb(60, 60, 60) };
                default:
                    return new Paleta { Nombre = "🌈 Normal (Multicolor)", Fondo = Color.FromArgb(250, 250, 252), Texto = Color.FromArgb(60, 60, 60), Boton = Color.FromArgb(100, 149, 237), BotonHover = Color.FromArgb(72, 118, 200), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(200, 220, 255), RichTexto = Color.FromArgb(60, 60, 60) };
            }
        }

        public FrmExpedientes()
        {
            InitializeComponent();
            _temaActual = FrmPacientes.TemaActualGlobal;
            foreach (var btn in new[] { btnGuardar, btnNuevo, btnTema })
            {
                Estilos.EstilizarBoton(btn);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            Estilos.EstilizarTextBox(txtTituloSesion);
            Estilos.EstilizarTextBox(txtDiagnostico);
            txtTituloSesion.BackColor = Color.White;
            txtDiagnostico.BackColor = Color.White;
            txtTituloSesion.BorderStyle = BorderStyle.FixedSingle;
            txtDiagnostico.BorderStyle = BorderStyle.FixedSingle;
            Estilos.EstilizarGrid(dgvExpedientes);
            rtbNotas.BackColor = Color.White;
            rtbNotas.BorderStyle = BorderStyle.FixedSingle;
            AplicarTema(_temaActual);
            CargarPacientes();
        }

        private void AplicarTema(FrmPacientes.Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            lblTitulo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            label1.ForeColor = p.Texto;
            groupBox1.ForeColor = p.Texto;
            foreach (var lbl in new[] { label2, label3, label4 })
            {
                lbl.ForeColor = p.Texto;
                lbl.BackColor = Color.Transparent;
            }
            cbPaciente.BackColor = Color.White; cbPaciente.ForeColor = Color.Black;
            txtTituloSesion.BackColor = Color.White; txtTituloSesion.ForeColor = Color.Black;
            txtDiagnostico.BackColor = Color.White; txtDiagnostico.ForeColor = Color.Black;
            rtbNotas.BackColor = Color.White; rtbNotas.ForeColor = p.RichTexto;
            foreach (var btn in new[] { btnGuardar, btnNuevo, btnTema })
            {
                btn.BackColor = p.Boton;
                btn.ForeColor = Color.White;
                btn.Tag = p.BotonHover;
            }
            dgvExpedientes.BackgroundColor = p.GridFondo;
            dgvExpedientes.DefaultCellStyle.BackColor = p.GridFondo;
            dgvExpedientes.DefaultCellStyle.ForeColor = p.GridTexto;
            dgvExpedientes.DefaultCellStyle.SelectionBackColor = p.GridSeleccion;
            dgvExpedientes.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvExpedientes.ColumnHeadersDefaultCellStyle.BackColor = p.Boton;
            dgvExpedientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExpedientes.EnableHeadersVisualStyles = false;
            foreach (var btn in new[] { btnGuardar, btnNuevo, btnTema })
                AplicarBordesRedondeados(btn, 10);
            AplicarBordesRedondeados(dgvExpedientes, 12);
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

        // ✅ FIX 1: IFNULL + TRIM para que ningún paciente desaparezca del combo
        // ✅ FIX 2: opción "Todos los pacientes" al inicio del combo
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

                    // Asegurar que ningún NombreCompleto quede vacío
                    foreach (DataRow r in dt.Rows)
                    {
                        if (string.IsNullOrWhiteSpace(r["NombreCompleto"].ToString()))
                            r["NombreCompleto"] = "(Paciente #" + r["IdPaciente"] + ")";
                    }

                    // Insertar fila "Todos" al inicio
                    var filaTodos = dt.NewRow();
                    filaTodos["IdPaciente"] = 0;
                    filaTodos["NombreCompleto"] = "── Todos los pacientes ──";
                    dt.Rows.InsertAt(filaTodos, 0);

                    cbPaciente.SelectedIndexChanged -= cbPaciente_SelectedIndexChanged;
                    cbPaciente.DataSource = null;
                    cbPaciente.DataSource = dt;
                    cbPaciente.DisplayMember = "NombreCompleto";
                    cbPaciente.ValueMember = "IdPaciente";
                    cbPaciente.SelectedIndexChanged += cbPaciente_SelectedIndexChanged;

                    if (cbPaciente.Items.Count > 0)
                        cbPaciente.SelectedIndex = 0; // "Todos" por defecto
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar pacientes: " + ex.Message); }
        }

        // ✅ FIX 3: Si idPaciente == 0, muestra TODOS los expedientes con nombre del paciente
        private void CargarExpedientes(int idPaciente)
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    string query;
                    if (idPaciente == 0)
                    {
                        query = @"SELECT e.IdExpediente,
                                         e.Fecha,
                                         TRIM(IFNULL(p.Nombre,'') || ' ' || IFNULL(p.Apellido,'')) AS Paciente,
                                         e.Titulo,
                                         IFNULL(e.Diagnostico,'') AS Diagnostico
                                  FROM Expedientes e
                                  INNER JOIN Pacientes p ON p.IdPaciente = e.IdPaciente
                                  ORDER BY e.Fecha DESC";
                    }
                    else
                    {
                        query = @"SELECT e.IdExpediente,
                                         e.Fecha,
                                         TRIM(IFNULL(p.Nombre,'') || ' ' || IFNULL(p.Apellido,'')) AS Paciente,
                                         e.Titulo,
                                         IFNULL(e.Diagnostico,'') AS Diagnostico
                                  FROM Expedientes e
                                  INNER JOIN Pacientes p ON p.IdPaciente = e.IdPaciente
                                  WHERE e.IdPaciente = @id
                                  ORDER BY e.Fecha DESC";
                    }

                    var da = new SQLiteDataAdapter(query, cn);
                    if (idPaciente != 0)
                        da.SelectCommand.Parameters.AddWithValue("@id", idPaciente);

                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvExpedientes.DataSource = dt;

                    if (dgvExpedientes.Columns.Contains("IdExpediente"))
                        dgvExpedientes.Columns["IdExpediente"].Visible = false;

                    // Renombrar encabezados
                    if (dgvExpedientes.Columns.Contains("Fecha"))
                        dgvExpedientes.Columns["Fecha"].HeaderText = "Fecha";
                    if (dgvExpedientes.Columns.Contains("Paciente"))
                        dgvExpedientes.Columns["Paciente"].HeaderText = "Paciente";
                    if (dgvExpedientes.Columns.Contains("Titulo"))
                        dgvExpedientes.Columns["Titulo"].HeaderText = "Título";
                    if (dgvExpedientes.Columns.Contains("Diagnostico"))
                        dgvExpedientes.Columns["Diagnostico"].HeaderText = "Diagnóstico";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar expedientes: " + ex.Message); }
        }

        private void cbPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPaciente.SelectedValue == null || cbPaciente.SelectedValue == DBNull.Value) return;
            try
            {
                int idPaciente = Convert.ToInt32(cbPaciente.SelectedValue);
                CargarExpedientes(idPaciente);
                LimpiarEditor();
            }
            catch { }
        }

        private void dgvExpedientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvExpedientes.CurrentRow == null) return;
            var fila = dgvExpedientes.CurrentRow;

            var val = fila.Cells["IdExpediente"].Value;
            if (val == null || val == DBNull.Value) return;

            _idExpedienteSeleccionado = Convert.ToInt32(val);
            txtTituloSesion.Text = Convert.ToString(fila.Cells["Titulo"].Value);
            txtDiagnostico.Text = Convert.ToString(fila.Cells["Diagnostico"].Value);

            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    var cmd = new SQLiteCommand("SELECT IFNULL(Notas,'') FROM Expedientes WHERE IdExpediente=@id", cn);
                    cmd.Parameters.AddWithValue("@id", _idExpedienteSeleccionado);
                    rtbNotas.Text = Convert.ToString(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar la nota: " + ex.Message); }

            btnGuardar.Text = "✏️ Actualizar Nota";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbPaciente.SelectedValue == null || cbPaciente.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Seleccione un paciente primero.", "Atención");
                return;
            }

            int idPacienteSel = Convert.ToInt32(cbPaciente.SelectedValue);

            // Si está en "Todos" y va a crear nuevo, avisar
            if (_idExpedienteSeleccionado == 0 && idPacienteSel == 0)
            {
                MessageBox.Show("Para crear un expediente nuevo debe seleccionar un paciente específico (no 'Todos').",
                                "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTituloSesion.Text))
            {
                MessageBox.Show("Por favor, ingrese un título para la sesión.", "Atención");
                return;
            }

            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    SQLiteCommand cmd;
                    if (_idExpedienteSeleccionado == 0)
                    {
                        cmd = new SQLiteCommand(
                            @"INSERT INTO Expedientes (IdPaciente, Fecha, Titulo, Notas, Diagnostico)
                              VALUES (@p, datetime('now','localtime'), @t, @n, @d)", cn);
                        cmd.Parameters.AddWithValue("@p", idPacienteSel);
                    }
                    else
                    {
                        cmd = new SQLiteCommand(
                            @"UPDATE Expedientes SET Titulo=@t, Notas=@n, Diagnostico=@d
                              WHERE IdExpediente=@id", cn);
                        cmd.Parameters.AddWithValue("@id", _idExpedienteSeleccionado);
                    }
                    cmd.Parameters.AddWithValue("@t", txtTituloSesion.Text.Trim());
                    cmd.Parameters.AddWithValue("@n", rtbNotas.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDiagnostico.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Expediente guardado exitosamente 🍥", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar manteniendo el filtro actual
                CargarExpedientes(Convert.ToInt32(cbPaciente.SelectedValue));
                LimpiarEditor();
            }
            catch (Exception ex) { MessageBox.Show("Error al guardar la nota: " + ex.Message); }
        }

        private void btnNuevo_Click(object sender, EventArgs e) => LimpiarEditor();

        private void LimpiarEditor()
        {
            _idExpedienteSeleccionado = 0;
            txtTituloSesion.Clear();
            txtDiagnostico.Clear();
            rtbNotas.Clear();
            btnGuardar.Text = "💾 Guardar Nota";
            txtTituloSesion.Focus();
        }

        private void FrmExpedientes_Load(object sender, EventArgs e)
        {
            foreach (var btn in new[] { btnGuardar, btnNuevo, btnTema })
            {
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }
            // ✅ FIX 4: recargar pacientes al mostrar el form (por si se agregaron nuevos)
            CargarPacientes();
        }
    }
}