using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Proyecto_FInal_G5_KN.EF;

namespace Proyecto_FInal_G5_KN.Models
{
    public class HorasExtrasVM
    {
        public int IdHoraExtra { get; set; }
        public long? IdUsuario { get; set; }
        public decimal CantidadHoras { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public virtual Usuarios Usuarios { get; set; }
    }
}