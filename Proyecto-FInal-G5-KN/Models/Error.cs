using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Error
    {
        public long IdError { get; set; }
        public long IdUsuario { get; set; }
        public string NombreUsuario { get; set; } 
        public string Mensaje { get; set; }
        public DateTime FechaHora { get; set; }
        public string Url { get; set; }
    }
}