using System.Drawing;
using System.Windows.Forms;

namespace GESTIONES.Recursos
{
    public static class Estilos
    {
        public static Color FondoPrincipal = ColorTranslator.FromHtml("#FFF5E1");
        public static Color PanelColor = ColorTranslator.FromHtml("#F7C8B0");
        public static Color BotonColor = ColorTranslator.FromHtml("#C97B63");
        public static Color BotonHover = ColorTranslator.FromHtml("#A5604A");
        public static Color TextoColor = ColorTranslator.FromHtml("#5A3A2E");

        public static void EstilizarBoton(Button btn)
        {
            btn.BackColor = BotonColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = BotonHover;
            btn.MouseLeave += (s, e) => btn.BackColor = BotonColor;
        }

        public static void EstilizarTextBox(TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.White;
            tb.ForeColor = TextoColor;
            tb.Font = new Font("Segoe UI", 10);
        }

        public static void EstilizarGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PanelColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoColor;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.DefaultCellStyle.SelectionBackColor = BotonColor;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}