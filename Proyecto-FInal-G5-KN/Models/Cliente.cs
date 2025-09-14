using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Cliente
    {
        public int idCliente { get; set; }
        public string nombre { get; set; }
        public string cedula { get; set; }
        public string celular { get; set; }
        public string correo { get; set; }
        public string factura { get; set; }
    }
}