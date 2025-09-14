using Proyecto_FInal_G5_KN.EF;
using System;

namespace Proyecto_FInal_G5_KN.Models
{
    public class Producto
    {
        public long IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Precio { get; set; }
        public int Stock { get; set; }
        public Nullable<int> IdProveedor { get; set; }

        public virtual Proveedores Proveedores { get; set; }
    }
}