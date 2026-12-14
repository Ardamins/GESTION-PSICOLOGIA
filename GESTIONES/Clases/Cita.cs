using System;

namespace GESTIONES.Clases
{
    public class Cita
    {
        public int IdCita { get; set; }
        public int IdPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; }
        public string Estado { get; set; } // Pendiente, Atendida, Cancelada
        public string Observacion { get; set; }
    }
}