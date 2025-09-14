using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto_FInal_G5_KN.Models
{
    public class AsignarTareas
    {
        public int idAsignarTarea { get; set; }
        public int idEmpleado { get; set; }
        public int idUsuario { get; set; }
        public string descripcion { get; set; }
        public bool estado { get; set; }
        public DateTime fechaInicio { get; set; }
        public string nombreUsuario { get; set; } 
        public string nombreEmpleado { get; set; } 
    }
}