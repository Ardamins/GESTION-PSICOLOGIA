using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using System.Windows.Forms;
using GESTIONES.Clases;
using GESTIONES.Recursos;

namespace GESTIONES.Forms
{
    public partial class FrmReportes : Form
    {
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
            public Color ResumenColor { get; set; }
        }

        private Paleta ObtenerPaleta(FrmPacientes.Tema tema)
        {
            switch (tema)
            {
                case FrmPacientes.Tema.CinnamonRoll:
                    return new Paleta { Nombre = "🍥 Cinnamon Roll", Fondo = Color.FromArgb(224, 247, 255), Texto = Color.FromArgb(70, 130, 180), Boton = Color.FromArgb(173, 216, 230), BotonHover = Color.FromArgb(135, 206, 235), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(173, 216, 230), ResumenColor = Color.FromArgb(135, 206, 235) };
                case FrmPacientes.Tema.HelloKitty:
                    return new Paleta { Nombre = "🎀 Hello Kitty", Fondo = Color.FromArgb(255, 240, 245), Texto = Color.FromArgb(180, 40, 80), Boton = Color.FromArgb(255, 105, 147), BotonHover = Color.FromArgb(220, 70, 120), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(255, 182, 193), ResumenColor = Color.FromArgb(255, 105, 147) };
                case FrmPacientes.Tema.Hombre:
                    return new Paleta { Nombre = "💙 Hombre", Fondo = Color.FromArgb(236, 240, 241), Texto = Color.FromArgb(44, 62, 80), Boton = Color.FromArgb(41, 128, 185), BotonHover = Color.FromArgb(31, 97, 141), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(41, 128, 185), ResumenColor = Color.FromArgb(41, 128, 185) };
                default:
                    return new Paleta { Nombre = "🌈 Normal (Multicolor)", Fondo = Color.FromArgb(250, 250, 252), Texto = Color.FromArgb(60, 60, 60), Boton = Color.FromArgb(100, 149, 237), BotonHover = Color.FromArgb(72, 118, 200), GridFondo = Color.White, GridTexto = Color.FromArgb(60, 60, 60), GridSeleccion = Color.FromArgb(200, 220, 255), ResumenColor = Color.FromArgb(100, 149, 237) };
            }
        }

        public FrmReportes()
        {
            InitializeComponent();
            _temaActual = FrmPacientes.TemaActualGlobal;
            foreach (var btn in new[] { btnFiltrar, btnExportar, btnTema })
            {
                Estilos.EstilizarBoton(btn);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            Estilos.EstilizarGrid(dgvReporte);
            dtpInicio.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpFin.Value = DateTime.Now;
            AplicarTema(_temaActual);
            GenerarReporte();
        }

        private void AplicarTema(FrmPacientes.Tema tema)
        {
            var p = ObtenerPaleta(tema);
            this.BackColor = p.Fondo;
            lblTitulo.ForeColor = p.Texto;
            lblTemaActual.ForeColor = p.Texto;
            lblTemaActual.Text = "Tema: " + p.Nombre;
            groupBox1.ForeColor = p.Texto;
            foreach (var lbl in new[] { label1, label2 }) { lbl.ForeColor = p.Texto; lbl.BackColor = Color.Transparent; }
            dtpInicio.CalendarForeColor = p.Texto;
            dtpInicio.CalendarTitleBackColor = p.Boton;
            dtpInicio.CalendarTitleForeColor = Color.White;
            dtpInicio.CalendarTrailingForeColor = p.Texto;
            dtpFin.CalendarForeColor = p.Texto;
            dtpFin.CalendarTitleBackColor = p.Boton;
            dtpFin.CalendarTitleForeColor = Color.White;
            dtpFin.CalendarTrailingForeColor = p.Texto;
            foreach (var btn in new[] { btnFiltrar, btnExportar, btnTema }) { btn.BackColor = p.Boton; btn.ForeColor = Color.White; btn.Tag = p.BotonHover; }
            lblResumen.ForeColor = p.ResumenColor;
            dgvReporte.BackgroundColor = p.GridFondo;
            dgvReporte.DefaultCellStyle.BackColor = p.GridFondo;
            dgvReporte.DefaultCellStyle.ForeColor = p.GridTexto;
            dgvReporte.DefaultCellStyle.SelectionBackColor = p.GridSeleccion;
            dgvReporte.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvReporte.ColumnHeadersDefaultCellStyle.BackColor = p.Boton;
            dgvReporte.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReporte.EnableHeadersVisualStyles = false;
            foreach (var btn in new[] { btnFiltrar, btnExportar, btnTema }) AplicarBordesRedondeados(btn, 10);
            AplicarBordesRedondeados(dgvReporte, 12);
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

        private void GenerarReporte()
        {
            try
            {
                using (var cn = Conexion.Obtener())
                {
                    cn.Open();
                    // SQLite concatena con ||  (el + es suma matemática)
                    string query = @"SELECT p.Fecha, pa.Nombre || ' ' || pa.Apellido AS Paciente,
                                            p.Concepto, p.Metodo, p.Monto
                                     FROM Pagos p
                                     INNER JOIN Pacientes pa ON pa.IdPaciente = p.IdPaciente
                                     WHERE p.Fecha >= @inicio AND p.Fecha <= @fin
                                     ORDER BY p.Fecha ASC";
                    var da = new SQLiteDataAdapter(query, cn);
                    da.SelectCommand.Parameters.AddWithValue("@inicio", dtpInicio.Value.ToString("yyyy-MM-dd"));
                    da.SelectCommand.Parameters.AddWithValue("@fin", dtpFin.Value.ToString("yyyy-MM-dd"));
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvReporte.DataSource = dt;
                    if (dgvReporte.Columns.Contains("Monto"))
                    {
                        dgvReporte.Columns["Monto"].DefaultCellStyle.Format = "'S/.' #,##0.00";
                        dgvReporte.Columns["Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    decimal total = 0;
                    foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["Monto"]);
                    lblResumen.Text = $"Total Recaudado en el periodo: S/. {total:N2}";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error al generar reporte: " + ex.Message); }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (dtpInicio.Value.Date > dtpFin.Value.Date) { MessageBox.Show("La fecha de inicio no puede ser mayor a la fecha fin.", "Atención"); return; }
            GenerarReporte();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0) { MessageBox.Show("No hay datos para exportar.", "Atención"); return; }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo CSV (Excel)|*.csv";
                sfd.FileName = $"Reporte_Pagos_{dtpInicio.Value:yyyyMMdd}_al_{dtpFin.Value:yyyyMMdd}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    string[] columnas = new string[dgvReporte.Columns.Count];
                    for (int i = 0; i < dgvReporte.Columns.Count; i++) columnas[i] = dgvReporte.Columns[i].HeaderText;
                    sb.AppendLine(string.Join(";", columnas));
                    foreach (DataGridViewRow row in dgvReporte.Rows)
                    {
                        string[] celdas = new string[dgvReporte.Columns.Count];
                        for (int i = 0; i < dgvReporte.Columns.Count; i++)
                            celdas[i] = (Convert.ToString(row.Cells[i].Value) ?? "").Replace(";", ",");
                        sb.AppendLine(string.Join(";", celdas));
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Reporte exportado exitosamente 🍥\nPuedes abrirlo con Excel.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Error al exportar: " + ex.Message); }
            }
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            foreach (var btn in new[] { btnFiltrar, btnExportar, btnTema })
            {
                btn.MouseEnter += Boton_MouseEnter;
                btn.MouseLeave += Boton_MouseLeave;
            }
        }
    }
}