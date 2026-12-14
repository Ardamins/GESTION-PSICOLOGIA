namespace GESTIONES.Clases
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string UsuarioLogin { get; set; }
        public string Clave { get; set; }
        public string Rol { get; set; } // "Psicologo" / "Admin"
    }
}