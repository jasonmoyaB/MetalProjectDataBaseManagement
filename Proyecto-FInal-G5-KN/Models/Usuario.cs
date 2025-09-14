using System;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int CedulaFisica { get; set; }
        public String Nombre { get; set; }
        public String Contrasenna { get; set; }
        public String Correo { get; set; }
        public String Telefono { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public String Genero { get; set; }
        public String Direccion { get; set; }
        public int IdRol { get; set; }
        public String Descripcion { get; set; }

    }
}