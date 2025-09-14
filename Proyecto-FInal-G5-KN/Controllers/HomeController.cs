
using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using Proyecto_FInal_G5_KN.Services;
using System;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace KProyecto.Controllers
{

    public class HomeController : Controller
    {
        

        Utilitarios service = new Utilitarios();
        
        #region Main
        [HttpGet]
        public ActionResult Main()
        {

            if (Session["Nombre"] == null)
            {
                TempData["Error"] = "Favor iniciar sesión para acceder a la página";
                return RedirectToAction("Index", "Home");
            }


            using (var dbContext = new taller_picadoEntities())
            {
                //contadores de cada cosa
                ViewBag.TotalProveedores = dbContext.Proveedores.Count();
                ViewBag.TotalProductos = dbContext.Productos.Count();
                ViewBag.TotalUsuarios = dbContext.Usuarios.Count();
               
                //ViewBag.TotalMaquinarias = dbContext.Maquinaria.Count();

                //ultimos 5 datos de cada tabla que tenemos 
                ViewBag.UltimosProveedores = dbContext.Proveedores
                .OrderByDescending(p => p.idProveedor)
                .Take(3)
                .ToList();

                ViewBag.UltimosProductos = dbContext.Productos
                    .OrderByDescending(p => p.IdProducto)
                    .Take(3)
                    .ToList();

                ViewBag.UltimosUsuarios = dbContext.Usuarios
                    .OrderByDescending(u => u.IdUsuario)
                    .Take(3)
                    .ToList();

                return View();
            }
        }
        #endregion
        #region PanelEmpleados
        public ActionResult PanelEmpleados()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                //Contador 
                ViewBag.TotalMaquinarias = dbContext.Maquinaria.Count(m=>m.estado=="Disponible");
                int idUsuario = Convert.ToInt32(Session["idUsuario"]);
                ViewBag.TotalTareas = dbContext.AsignarTarea.Count(t=>t.estado==false && t.IdUsuario == idUsuario);


                //tabla ultimos registros
                ViewBag.UltimosMaquinarias = dbContext.Maquinaria
                    .Where(m => m.estado == "Disponible")
                    .OrderByDescending(m=>m.idMaquina)
                    .Take(3)
                    .ToList();

                var tareasPendientes = dbContext.AsignarTarea
                    .Where(t=>t.estado == false && t.IdUsuario == idUsuario)
                    .OrderBy(t => t.idAsignarTarea)
                    .Take(3)
                    .ToList();
                ViewBag.UltimasTareas = tareasPendientes;
                if (!tareasPendientes.Any())
                {
                    ViewBag.Mensaje = "No tienes tareas por hacer.";
                }

                
            }
                return View();

        }
        #endregion
        #region Index
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public ActionResult Index(Autenticacion autenticacion)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                //con linq
                // Verificar si el usuario existe en la base de datos
                //var usuario = dbContext.Usuarios
                //    .FirstOrDefault(u => u.Correo == autenticacion.Correo && u.Contrasenna == autenticacion.Contrasenna);

                //con sp
                var result = dbContext.ValidarInicioSesion(
                    autenticacion.Correo,
                    autenticacion.Contrasenna).FirstOrDefault();


                if (result != null)
                {
                    Session["IdUsuario"] = result.IdUsuario;
                    Session["Nombre"] = result.Nombre;
                    Session["IdRol"] = result.IdRol;
                    Session["Descripcion"] = result.Descripcion;
                    //si es rol 4 lo manda aca
                    if (result.IdRol == 4)
                    {
                        return RedirectToAction("PanelEmpleados", "Home");
                    }
                    else
                    {
                        // si el usuario existe, redirigir a la vista principal
                        return RedirectToAction("Main", "Home");
                    }

                }
                // Si el usuario no existe, mostrar un mensaje de error
                ViewBag.Mensaje = "Usuario o contraseña incorrectos";
            }
            return View();
        }
        #endregion

        #region CrearCuenta
        [HttpGet]
        public ActionResult CrearCuenta()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CrearCuenta(Autenticacion autenticacion)
        {

            using (var dbContext = new taller_picadoEntities())
            {
                bool cedulaExiste = dbContext.Usuarios.Any(u => u.CedulaFisica == autenticacion.CedulaFisica);

                if (cedulaExiste)
                {
                    ViewBag.Mensaje = "La cédula ya está registrada";
                    return View(autenticacion); //para que no se pierdan los datos del formulario
                }

                dbContext.Usuarios.Add(new Usuarios
                {
                    CedulaFisica = autenticacion.CedulaFisica,
                    Nombre = autenticacion.Nombre,
                    Contrasenna = autenticacion.Contrasenna,
                    Correo = autenticacion.Correo,
                    IdRol = 4, //un rol por defecto, por ejemplo, 4 para usuario normal

                });

                var result = dbContext.SaveChanges();


                ViewBag.Mensaje = "¡Usuario registrado exitosamente";
                return View("Index");
            }
        }
        #endregion




        #region Recuperar Contraseña

        [HttpGet]
        public ActionResult RecuperacionCuenta()
        {
            return View();
        }


        [HttpPost]
        public ActionResult RecuperacionCuenta(Autenticacion autenticacion)
        {

            using (var dbContext = new taller_picadoEntities())
            {
                var result = dbContext.Usuarios.FirstOrDefault(u => u.Correo == autenticacion.Correo);

                if (result != null)
                {
                    // Generar contraseña temporal
                    string nuevaPass = Guid.NewGuid().ToString().Substring(0, 8);
                    result.Contrasenna = nuevaPass;
                    dbContext.SaveChanges();

                    StringBuilder mensaje = new StringBuilder();

                    mensaje.Append("<div style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>");
                    mensaje.Append("<div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1);'>");

                    mensaje.Append("<h2 style='color: #4CAF50;'>Recuperación de Contraseña</h2>");
                    mensaje.Append("<p>Estimado <strong>" + result.Nombre + "</strong>,</p>");

                    mensaje.Append("<p>Hemos recibido una solicitud para recuperar el acceso a su cuenta.</p>");
                    mensaje.Append("<p>Su nueva contraseña temporal es:</p>");

                    mensaje.Append("<p style='font-size: 20px; font-weight: bold; background-color: #e8f5e9; padding: 10px; border-radius: 5px; display: inline-block;'>" + nuevaPass + "</p>");

                    mensaje.Append("<p style='margin-top: 20px;'>Por motivos de seguridad, le recomendamos que cambie esta contraseña tan pronto como inicie sesión en el sistema.</p>");

                    mensaje.Append("<p>Gracias por utilizar nuestra plataforma.</p>");

                    mensaje.Append("<hr style='margin-top: 30px;'>");
                    mensaje.Append("<p style='font-size: 12px; color: #888888;'>Este correo fue generado automáticamente, por favor no responda a este mensaje.</p>");

                    mensaje.Append("</div>");
                    mensaje.Append("</div>");

                    if (service.EnviarCorreo(result.Correo, mensaje.ToString(), "Recuperación de contraseña"))
                    {
                        ViewBag.Mensaje = "El correo se envió exitosamente, revisa tu bandeja.";
                        return View();
                    }

                    ViewBag.Error = "No se pudo enviar el correo de recuperación.";
                    return View();
                }

                ViewBag.Error = "No se encontró un usuario con ese correo.";
                return View();
            }
        }
        #endregion



        


    }

}