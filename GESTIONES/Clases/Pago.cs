using System;

namespace GESTIONES.Clases
{
    public class Pago
    {
        public int IdPago { get; set; }
        public int IdPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Metodo { get; set; }
    }
}