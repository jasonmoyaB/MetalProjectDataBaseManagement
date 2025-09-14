using System;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Factura
    {
        public int idFactura { get; set; }

        public DateTime? fechaEmision { get; set; }

        public int? idEmpleado { get; set; }

        public int? idCliente { get; set; }

        public decimal? total { get; set; }

        public string nombreCliente { get; set; }

        public string nombreEmpleado { get; set; }

    }
}