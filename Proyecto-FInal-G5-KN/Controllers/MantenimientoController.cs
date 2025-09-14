using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System.Data.Common.CommandTrees;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Proyecto_FInal_G5_KN.Controllers

{
    [FiltroAdministrador]
    public class MantenimientoController : Controller
    {

        #region RegistrarProductos
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult RegistrarProductos()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                //llamar a la referencia de proveedores para el droplist
                ViewBag.Proveedores = new SelectList(dbContext.Proveedores.ToList(), "IdProveedor", "nombreEmpresa");
                return View();
            }
        }
        [HttpPost]
        [FiltroAdministrador]
        public ActionResult RegistrarProductos(Producto producto)
        {

            using (var dbContext = new taller_picadoEntities())
            {
                ViewBag.Proveedores = new SelectList(dbContext.Proveedores.ToList(), "IdProveedor", "nombreEmpresa");
                bool ProductoExiste = dbContext.Productos.Any(m => m.Nombre == producto.Nombre);
                if (ProductoExiste)
                {

                    ViewBag.Error = "El producto ya esta registrado";
                    return View(producto); //para que no se pierdan los datos del formulario
                }
                dbContext.Productos.Add(new Productos
                {
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    Stock = producto.Stock,
                    IdProveedor = producto.IdProveedor
                });
                var result = dbContext.SaveChanges();

                ViewBag.Mensaje = "Producto agregado correctamente";
                return View();
            }

        }
        #endregion RegistrarProductos

        #region ConsultarProductos
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult Productos()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var lista = dbContext.Productos.ToList();
                var listaModelos = lista.Select(p => new Producto
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = (int)p.Precio,
                    Stock = p.Stock,
                    IdProveedor = p.IdProveedor
                }).ToList();


                return View(listaModelos);
            }
        }
        #endregion ConsultarProductos

        #region EditarProducto
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult EditarProducto(int? id)
        {
            if (!id.HasValue || id <= 0)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            using (var dbContext = new taller_picadoEntities())
            {
                var productoEntidad = dbContext.Productos.Find(id.Value);
                if (productoEntidad == null)
                    return HttpNotFound();


                var productoModel = new Producto
                {
                    IdProducto = productoEntidad.IdProducto,
                    Nombre = productoEntidad.Nombre,
                    Descripcion = productoEntidad.Descripcion,
                    Precio = (int)productoEntidad.Precio,
                    Stock = productoEntidad.Stock,
                    IdProveedor = productoEntidad.IdProveedor
                };


                ViewBag.Proveedores = new SelectList(dbContext.Proveedores.ToList(), "IdProveedor", "nombreEmpresa", productoModel.IdProveedor);

                return View(productoModel);
            }
        }

        [HttpPost]
        [FiltroAdministrador]
        public ActionResult EditarProducto(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                using (var dbContext = new taller_picadoEntities())
                {
                    ViewBag.Proveedores = new SelectList(dbContext.Proveedores.ToList(), "IdProveedor", "nombreEmpresa", producto.IdProveedor);
                }
                return View(producto);
            }

            using (var dbContext = new taller_picadoEntities())
            {
                var productoEntidad = dbContext.Productos.Find(producto.IdProducto);
                if (productoEntidad == null)
                    return HttpNotFound();

                // recargo campos
                productoEntidad.Nombre = producto.Nombre;
                productoEntidad.Descripcion = producto.Descripcion;
                productoEntidad.Precio = producto.Precio;
                productoEntidad.Stock = producto.Stock;
                productoEntidad.IdProveedor = producto.IdProveedor;

                dbContext.SaveChanges();

                TempData["Mensaje"] = "Producto actualizado correctamente";

                // recargo proveedores para dropdown
                ViewBag.Proveedores = new SelectList(dbContext.Proveedores.ToList(), "IdProveedor", "nombreEmpresa", producto.IdProveedor);

                return View(producto);
            }
        }
        #endregion editarProducto

        #region ConsultarProducto
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult ConsultarUsuarios()
        {
            using (var DbContext = new taller_picadoEntities())
            {
                var lista = DbContext.Usuarios.Include("Rol").ToList();
                var listaModelos = lista.Select(u => new Usuarios
                {
                    IdUsuario = u.IdUsuario,
                    CedulaFisica = u.CedulaFisica,
                    Nombre = u.Nombre,
                    Correo = u.Correo,
                    Telefono = u.Telefono,
                    Descripcion = u.Descripcion = u.Rol.Descripcion,

                }).ToList();
                return View(listaModelos);
            }

        }
        #endregion
        #region ElminarProducto
        //[HttpGet]
        //public ActionResult EliminarProducto(int IdProducto)
        //{
        //    using (var dbContext = new taller_picadoEntities())
        //    {
        //        var producto = dbContext.Productos.FirstOrDefault(p => p.IdProducto == IdProducto);
        //        if (producto == null)
        //            return HttpNotFound();

        //        return View(producto);
        //    }
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult EliminarProducto(int IdProducto, FormCollection form)
        //{
        //    using (var dbContext = new taller_picadoEntities())
        //    {
        //        var producto = dbContext.Productos.FirstOrDefault(p => p.IdProducto == IdProducto);
        //        if (producto == null)
        //            return HttpNotFound();

        //        dbContext.Productos.Remove(producto);
        //        dbContext.SaveChanges();

        //        return RedirectToAction("Index");
        //    }
        //}

        #endregion

        #region EditarUsuario
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult EditarUsuario(int id)
        {


            using (var dbContext = new taller_picadoEntities())
            {
                var usuario = dbContext.Usuarios.Include("Rol").FirstOrDefault(u => u.IdUsuario == id);
                if (usuario == null)
                    return HttpNotFound();

                ViewBag.Roles = new SelectList(dbContext.Rol.ToList(), "IdRol", "Descripcion", usuario.IdRol);
                return View(usuario);
            }



        }
        [HttpPost]
        [FiltroAdministrador]
        public ActionResult EditarUsuario(Usuarios usuarioEditado)
        {
            if (!ModelState.IsValid)
            {
                using (var dbContext = new taller_picadoEntities())
                {
                    ViewBag.Roles = new SelectList(dbContext.Rol.ToList(), "IdRol", "Descripcion", usuarioEditado.IdRol);
                }
                return View(usuarioEditado);
            }

            using (var dbContext = new taller_picadoEntities())
            {
                // Validar que la cédula no esté duplicada en otro usuario
                bool cedulaExiste = dbContext.Usuarios.Any(u => u.CedulaFisica == usuarioEditado.CedulaFisica && u.IdUsuario != usuarioEditado.IdUsuario);
                if (cedulaExiste)
                {
                    ViewBag.Roles = new SelectList(dbContext.Rol.ToList(), "IdRol", "Descripcion", usuarioEditado.IdRol);
                    ViewBag.Error = "La cédula ya está registrada para otro usuario.";
                    return View(usuarioEditado);
                }

                var usuario = dbContext.Usuarios.Find(usuarioEditado.IdUsuario);
                if (usuario == null)
                    return HttpNotFound();

                usuario.CedulaFisica = usuarioEditado.CedulaFisica;
                usuario.Nombre = usuarioEditado.Nombre;
                usuario.Correo = usuarioEditado.Correo;
                usuario.Telefono = usuarioEditado.Telefono;
                usuario.IdRol = usuarioEditado.IdRol;

                dbContext.SaveChanges();

                ViewBag.Mensaje = "Usuario editado correctamente";
                ViewBag.Roles = new SelectList(dbContext.Rol.ToList(), "IdRol", "Descripcion", usuarioEditado.IdRol);

                return View(usuarioEditado);
            }
        }
        #endregion editarUsuario


        

        }
    }




