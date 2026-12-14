using System;
using System.IO;
using System.Windows.Forms;
using GESTIONES.Clases;
using GESTIONES.Forms;

namespace GESTIONES
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Conexion.InicializarBaseDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar la base de datos:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // no abrir el login si la BD falló
            }

            Application.Run(new FrmLogin());
        }
    }
}