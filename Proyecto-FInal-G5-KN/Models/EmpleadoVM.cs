namespace Proyecto_FInal_G5_KN.Models
{
    internal class EmpleadoVM
    {
        public int IdEmpleado { get; set; }
        public int idUsuario { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }
        public decimal? Salario { get; set; }
        public string Cedula { get; set; }
    }
}