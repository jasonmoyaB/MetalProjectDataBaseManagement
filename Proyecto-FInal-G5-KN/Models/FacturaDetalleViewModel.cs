using Proyecto_FInal_G5_KN.EF;
using System.Collections.Generic;

namespace Proyecto_FInal_G5_KN.Models
{
    public class FacturaDetalleViewModel
    {
        public Factura Factura { get; set; }

        public IEnumerable<DetallesFactura> DetalleFacturas { get; set; }

        public List<DetalleCarrito> Detalles { get; set; }

        public IEnumerable<EF.Clientes> Clientes { get; set; }

        public IEnumerable<EF.Empleados> Empleados { get; set; }

        public IEnumerable<EF.Productos> Productos { get; set; }

    }
}
