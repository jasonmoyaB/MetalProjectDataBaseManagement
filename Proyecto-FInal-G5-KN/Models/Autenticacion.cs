using System;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Autenticacion
    {
        public int IdUsuario { get; set; }
        public int CedulaFisica { get; set; }
        public String Nombre { get; set; }
        public String Contrasenna { get; set; }
        public String Correo { get; set; }
        public int IdRol { get; set; }
        public String Descripcion { get; set; }

    }
}