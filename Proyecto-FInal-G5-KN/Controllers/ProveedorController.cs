using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System.Linq;
using System.Web.Mvc;


namespace Proyecto_FInal_G5_KN.Controllers
{
    public class ProveedorController : Controller
    {
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult ConsultarProveedor()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var ListaProveedores = dbContext.Proveedores.ToList();
                var ListaModelos = ListaProveedores.Select(p => new Proveedor
                {
                    idProveedor = p.idProveedor,
                    nombreEmpresa = p.nombreEmpresa,
                    celular = p.celular,
                    correo = p.correo,

                }).ToList();
                return View(ListaModelos);
            }

        }

        [HttpGet]
        [FiltroAdministrador]
        public ActionResult RegistrarProveedores()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                ViewBag.Empleados = new SelectList(dbContext.Empleados.ToList(), "idEmpleado", "nombre");
            }
            return View(new Proveedor());
        }

        [HttpPost]
        [FiltroAdministrador]
        public ActionResult RegistrarProveedores(Proveedor proveedor)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                //cargar lista empleados para el dropdown
                ViewBag.Empleados = new SelectList(dbContext.Empleados.ToList(), "idEmpleado", "nombre", proveedor.idEmpleado);

                //que no exista proveedor con mismo nombre
                bool existe = dbContext.Proveedores.Any(p => p.nombreEmpresa == proveedor.nombreEmpresa);
                if (existe)
                {
                    ViewBag.Mensaje = "El proveedor ya está registrado";
                    return View(proveedor);  // formulario con mensaje y datos
                }

                // crear nuevo proveedor
                var nuevoProveedor = new Proveedores
                {
                    idEmpleado = proveedor.idEmpleado,
                    nombreEmpresa = proveedor.nombreEmpresa,
                    correo = proveedor.correo,
                    celular = proveedor.celular
                };

                dbContext.Proveedores.Add(nuevoProveedor);
                dbContext.SaveChanges();

                TempData["Mensaje"] = "¡Proveedor registrado exitosamente!";
                return RedirectToAction("ConsultarProveedor");
            }
        }

        [HttpPost]
        [FiltroAdministrador]
        public ActionResult EditarProveedor(Proveedor proveedor)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var provExistente = dbContext.Proveedores.Find(proveedor.idProveedor);

                if (provExistente == null)
                {
                    return HttpNotFound();
                }

                provExistente.nombreEmpresa = proveedor.nombreEmpresa;
                provExistente.correo = proveedor.correo;
                provExistente.celular = proveedor.celular;

                dbContext.SaveChanges();

                TempData["Mensaje"] = "¡Proveedor actualizado exitosamente!";
                return RedirectToAction("ConsultarProveedor");
            }
        }


    }

}






