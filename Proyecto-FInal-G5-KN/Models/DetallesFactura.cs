namespace Proyecto_FInal_G5_KN.Models
{
    public class DetallesFactura
    {
        public int idDetalle { get; set; }

        public int? idFactura { get; set; }

        public virtual int Factura { get; set; }

        public int? idProducto { get; set; }

        public string nombreProducto { get; set; }

        public int? cantidad { get; set; }

        public decimal? precioUnitario { get; set; }

        public decimal? subtotal { get; set; }
    }
}