using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; 

namespace Proyecto_FInal_G5_KN.Controllers
{
    public class ErroresController : Controller
    {
        [HttpGet]
        public ActionResult ConsultarErrores()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var erroresEF = dbContext.Errores.ToList();
                var usuariosEF = dbContext.Usuarios.ToList(); 

                var erroresModel = erroresEF.Select(e => new Models.Error
                {
                    IdError = e.IdErrores,
                    IdUsuario = e.IdUsuario,
                    NombreUsuario = usuariosEF.FirstOrDefault(u => u.IdUsuario == e.IdUsuario)?.Nombre ?? "Desconocido",
                    Mensaje = e.Mensaje,
                    FechaHora = e.FechaHora,
                    Url = e.Url
                }).ToList();

                return View(erroresModel);
            }
        }

        [HttpGet]
        public ActionResult RegistrarErrores()
        {
            return View();
        }
        [HttpPost]
        public ActionResult RegistrarErrores(Error error)
        {
            int IdUsuario;

            if (Session["IdUsuario"] != null && int.TryParse(Session["IdUsuario"].ToString(), out IdUsuario))
                using (var dbContext = new taller_picadoEntities())
            {
                
                var nuevoError = new Errores
                {
                    IdUsuario = IdUsuario,
                    Mensaje = error.Mensaje,
                    FechaHora = DateTime.Now,
                    Url = error.Url 
                };

                dbContext.Errores.Add(nuevoError);
                dbContext.SaveChanges();
            }
            ViewBag.Mensaje = "El error ha sido registrado exitosamente.";
            return View(); 
        }
    }
}
