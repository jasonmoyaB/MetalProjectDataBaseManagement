using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Mantenimientos
    {
        

        public int idMantenimiento { get; set; }
        public int idMaquina { get; set; }
        public string nombreMaquina { get; set; }

        public DateTime fechaMantenimiento { get; set; }
        public string tipoCorrectivoPreventivo { get; set; }
        public string descripcion{ get; set; }
    }
}