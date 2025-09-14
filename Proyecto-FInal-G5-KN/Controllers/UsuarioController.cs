using Proyecto_FInal_G5_KN.EF;
using System.Linq;
using System.Web.Mvc;



namespace Proyecto_FInal_G5_KN.Controllers
{

    public class UsuarioController : Controller
    {
        [HttpGet]
        public ActionResult EditarPerfil()
        {
            if (Session["IdUsuario"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            long idUsuario = long.Parse(Session["IdUsuario"].ToString());

            using (var dbContext = new taller_picadoEntities())
            {
                var usuario = dbContext.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
                if (usuario == null)
                {
                    return HttpNotFound();
                }


                return View(usuario); // devolvés el modelo a la vista correctamente
            }

        }
        [HttpPost]
        public ActionResult EditarPerfil(Usuarios modelo, string NuevaContrasenna)
        {
            if (Session["IdUsuario"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            long idUsuario = long.Parse(Session["IdUsuario"].ToString());

            using (var dbContext = new taller_picadoEntities())
            {
                var usuario = dbContext.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
                if (usuario == null)
                {
                    ViewBag.Mensaje = "Usuario no encontrado.";
                    return View(modelo);
                }

                bool sinCambios = usuario.Nombre == modelo.Nombre &&
                                  usuario.Correo == modelo.Correo &&
                                  usuario.Telefono == modelo.Telefono &&
                                  usuario.FechaNacimiento == modelo.FechaNacimiento &&
                                  usuario.Direccion == modelo.Direccion &&
                                  (string.IsNullOrWhiteSpace(NuevaContrasenna) || usuario.Contrasenna == NuevaContrasenna);

                if (sinCambios)
                {
                    ViewBag.Mensaje = "Favor cambiar datos para guardar.";
                    return View(modelo);
                }
                usuario.Direccion = modelo.Direccion;
                usuario.FechaNacimiento = modelo.FechaNacimiento;
                usuario.Telefono = modelo.Telefono;
                usuario.Nombre = modelo.Nombre;
                usuario.Correo = modelo.Correo;

                if (!string.IsNullOrWhiteSpace(NuevaContrasenna))
                {
                    usuario.Contrasenna = NuevaContrasenna;
                }

                dbContext.SaveChanges();

                Session["Nombre"] = usuario.Nombre;

                TempData["Mensaje"] = "Perfil actualizado correctamente.";

                return RedirectToAction("EditarPerfil");
            }
        }
        public ActionResult CerrarSesion()
        {
            return View();
        }
        public ActionResult ConfirmarCerrarSesion()
        {
            Session.Clear();
            Session.Abandon();
            TempData["Mensaje"] = "Sesión cerrada exitosamente.";
            return RedirectToAction("Index", "Home");
        }

    }

}




