using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Proyecto_FInal_G5_KN.Controllers
{
    public class FacturaController : Controller
    {
        #region RegistroFactura vista lista de facturas
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult RegistroFactura()
        {
            using (var dbContext = new taller_picadoEntities())
            {

                var facturas = dbContext.Facturas
                .Include("Clientes")
                .Include("Empleados")
                .ToList();

                var listaModelos = facturas.Select(p => new Factura
                {
                    idFactura = p.idFactura,
                    fechaEmision = p.fechaEmision,
                    total = ObtenerSubtotales(p.idFactura),
                    nombreCliente = p.Clientes != null ? p.Clientes.nombre : "Sin cliente",
                    nombreEmpleado = p.Empleados != null ? p.Empleados.nombre : "Sin empleado"

                }).ToList();

                return View(listaModelos);
            }
        }
        #endregion Facturas

        #region VerFactura vista una factura
        
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult VerFactura(int? id)
        {
            if (!id.HasValue || id <= 0)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            using (var dbContext = new taller_picadoEntities())
            {
                var facturaEntidad = dbContext.Facturas
                    .Include("Clientes")
                    .Include("Empleados")
                    .FirstOrDefault(f => f.idFactura == id.Value);

                if (facturaEntidad == null)
                    return HttpNotFound();

                var factura = new Factura
                {
                    idFactura = facturaEntidad.idFactura,
                    fechaEmision = facturaEntidad.fechaEmision,
                    idEmpleado = facturaEntidad.idEmpleado,
                    idCliente = (int)facturaEntidad.idCliente,
                    total = ObtenerSubtotales(facturaEntidad.idFactura),
                    nombreCliente = facturaEntidad.Clientes.nombre,
                    nombreEmpleado = facturaEntidad.Empleados.nombre
                };

                var detallesEntidad = dbContext.DetalleFactura
                    .Include("Productos")
                    .Where(d => d.idFactura == id.Value)
                    .ToList();

                var detalles = detallesEntidad.Select(d => new DetallesFactura
                {
                    idDetalle = d.idDetalle,
                    idFactura = d.idFactura,
                    nombreProducto = d.Productos.Descripcion,
                    cantidad = d.cantidad,
                    precioUnitario = d.precioUnitario,
                    subtotal = d.subtotal
                }).ToList();

                var viewModel = new FacturaDetalleViewModel
                {
                    Factura = factura,
                    DetalleFacturas = detalles
                };

                return View(viewModel);
            }
        }

        #endregion

        #region CrearFactura 

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult CrearFactura()
        {
            using (var db = new taller_picadoEntities())
            {
                var idUsuario = long.Parse(Session["idUsuario"].ToString());

                var viewModel = new FacturaDetalleViewModel
                {
                    Factura = new Factura
                    {
                        fechaEmision = DateTime.Now,
                        total = ObtenerSubtotalesCarrito((int)(idUsuario))
                    },
                    Detalles = db.DetalleCarrito
                        .Where(c => c.idUsuario == idUsuario)
                        .Include("Productos")
                        .ToList(),
                    Clientes = db.Clientes.ToList(),
                    Empleados = db.Empleados.ToList(),
                    Productos = db.Productos.ToList()
                };

                return View(viewModel);
            }
        }


        [HttpPost]
        [FiltroAdministrador]
        public ActionResult CrearFactura(FacturaDetalleViewModel model)
        {

            var idUsuario = long.Parse(Session["idUsuario"].ToString());

            using (var db = new taller_picadoEntities())
            {
                //Recarga listas 
                if (!ModelState.IsValid) 
                { 
                    model.Clientes = db.Clientes.ToList();
                    model.Empleados = db.Empleados.ToList();
                    model.Productos = db.Productos.ToList();
                    return View(model);
                }

                //Creación de la factura
                var factura = new Factura
                {
                    fechaEmision = model.Factura.fechaEmision,
                    idCliente = model.Factura.idCliente,
                    idEmpleado = model.Factura.idEmpleado,
                    total = ObtenerSubtotalesCarrito((int)(idUsuario))
                };

                //Convertirlo a la factura de EF
                var facturaEF = new Facturas
                {
                    fechaEmision = factura.fechaEmision,
                    idCliente = factura.idCliente,
                    idEmpleado = factura.idEmpleado,
                    total = factura.total,
                };

                db.Facturas.Add(facturaEF);
                db.SaveChanges();

                int idGenerado = facturaEF.idFactura;

                //Agregar detalles de la factura
                var detallesCarrito = db.DetalleCarrito
                .Where(c => c.idUsuario == idUsuario)
                .Include("Productos")
                .ToList();

                foreach (var item in detallesCarrito)
                {
                    var detalleFactura = new DetalleFactura
                    {
                        idFactura = idGenerado,
                        idProducto = item.idProducto,
                        cantidad = item.cantidad,
                        precioUnitario = item.Productos.Precio,
                        subtotal = item.cantidad * item.Productos.Precio
                    };
                    db.DetalleFactura.Add(detalleFactura);
                }

                db.SaveChanges();

                //Limpieza de carrito
                var carrito = db.DetalleCarrito
                                .Where(c => c.idUsuario == idUsuario)
                                .ToList();

                foreach (var item in carrito)
                    db.DetalleCarrito.Remove(item);

                db.SaveChanges();

                //Return
                TempData["Mensaje"] = "Factura fue emitida correctamente";
                return RedirectToAction("VerFactura", "Factura", new { id = idGenerado });
            }
        }

        [HttpPost]
        public ActionResult AgregarDetalleCarrito(int idProducto, int cantidad)
        {
            try
            {
                int idUsuario = int.Parse(Session["idUsuario"].ToString());

                using (var db = new taller_picadoEntities())
                {
                    var producto = db.Productos.FirstOrDefault(p => p.IdProducto == idProducto);

                    var detalle = new DetalleCarrito
                    {
                        idUsuario = idUsuario,
                        idProducto = idProducto,
                        cantidad = cantidad
                    };

                    db.DetalleCarrito.Add(detalle);
                    db.SaveChanges();
                }

                return RedirectToAction("CrearFactura");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("CrearFactura");
            }
        }






        #endregion

        #region AgregarDetalle

        [HttpPost]
        public JsonResult AgregarDetalle(int idFactura, int idProducto, int cantidad, decimal precioUnitario, decimal subtotal)
        {
            using (var db = new taller_picadoEntities())
            {
                var detalle = new EF.DetalleFactura
                {
                    idFactura = idFactura,
                    idProducto = idProducto,
                    cantidad = cantidad,
                    precioUnitario = precioUnitario,
                    subtotal = subtotal
                };

                db.DetalleFactura.Add(detalle);
                db.SaveChanges();

                return Json(new { success = true });
            }
        }

        #endregion

        #region EliminarDetalleCarrito

        [HttpPost]
        public ActionResult EliminarDetalleCarrito(int idDetalleCarrito)
        {
            using (var db = new taller_picadoEntities())
            {
                var detalle = db.DetalleCarrito.Find(idDetalleCarrito);
                if (detalle != null)
                {
                    db.DetalleCarrito.Remove(detalle);
                    db.SaveChanges();
                }
            }

            // Redirige de nuevo a la vista de factura (o carrito)
            return RedirectToAction("CrearFactura");
        }


        #endregion
        #region Function ObtenerSubtotal(idFactura) 
        //Para obtener el total que se pagó en una factura

        private decimal ObtenerSubtotales(int idFactura)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                return dbContext.DetalleFactura
                    .Where(x => x.idFactura == idFactura)
                    .Select(x => x.subtotal ?? 0)
                    .DefaultIfEmpty(0)
                    .Sum();
            }
        }

        private decimal ObtenerSubtotalesCarrito(int idUsuario)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var result = dbContext.ObtenerSubtotalCarrito(idUsuario);
                decimal subtotal = result.FirstOrDefault() ?? 0;
                return subtotal;
            }
        }

        #endregion
    }
}