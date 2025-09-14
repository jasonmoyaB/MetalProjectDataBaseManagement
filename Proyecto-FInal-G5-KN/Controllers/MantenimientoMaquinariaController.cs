using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;


namespace Proyecto_FInal_G5_KN.Controllers
{
    
    public class MantenimientoMaquinariaController : Controller
    {
        [HttpGet]
        
        public ActionResult RegistrarMantenimientoMaquinaria()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                // Llenar el dropdown de maquinaria
                ViewBag.Maquinaria = new SelectList(dbContext.Maquinaria.ToList(), "idMaquina", "nombre");
                return View(new Mantenimientos());
            }

        }
        [HttpPost]
        
        public ActionResult RegistrarMantenimientoMaquinaria(Mantenimientos mantenimiento)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                ViewBag.Maquinaria = new SelectList(dbContext.Maquinaria.ToList(), "idMaquina", "nombre");

                if (!ModelState.IsValid)
                {
                    ViewBag.Error = "Por favor, complete todos los campos requeridos.";
                    return View(mantenimiento);
                }

                var nuevoMantenimiento = new Mantenimiento
                {
                    idMaquina = mantenimiento.idMaquina,
                    fechaMantenimiento = mantenimiento.fechaMantenimiento,
                    tipoCorrectivoPreventivo = mantenimiento.tipoCorrectivoPreventivo,
                    descripcion = mantenimiento.descripcion
                };

                dbContext.Mantenimiento.Add(nuevoMantenimiento);
                dbContext.SaveChanges();

                ViewBag.Mensaje = "Mantenimiento registrado correctamente.";
                return View(new Mantenimientos()); // limpia el form
            }
        }
        [HttpGet]
        
        public ActionResult ConsultarMantenimiento()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var listaMantenimiento = dbContext.Mantenimiento.Include("Maquinaria").ToList();

                var listaViewModel = listaMantenimiento.Select(m => new Mantenimientos
                {
                    idMantenimiento = m.idMantenimiento,
                    idMaquina = (int)m.idMaquina,
                    fechaMantenimiento = (DateTime)m.fechaMantenimiento,
                    tipoCorrectivoPreventivo = m.tipoCorrectivoPreventivo,
                    descripcion = m.descripcion,
                    nombreMaquina = m.Maquinaria.nombre
                }).ToList();

                return View(listaViewModel);
            }
        }
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult EditarMantenimiento(int id) {

            using (var dbContext = new taller_picadoEntities())
            {
                var mantenimiento = dbContext.Mantenimiento.Find(id);
                
                ViewBag.Maquinaria = new SelectList(dbContext.Maquinaria.ToList(), "idMaquina", "nombre");

                var model = new Mantenimientos
                {
                    idMantenimiento = mantenimiento.idMantenimiento,
                    idMaquina = mantenimiento.idMaquina ?? 0,
                    fechaMantenimiento = mantenimiento.fechaMantenimiento ?? DateTime.Now,
                    tipoCorrectivoPreventivo = mantenimiento.tipoCorrectivoPreventivo,
                    descripcion = mantenimiento.descripcion
                };
                return View(model);
            }

               
        }
        [HttpPost]
        [FiltroAdministrador]
        public ActionResult EditarMantenimiento(Mantenimientos mantenimiento)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                ViewBag.Maquinaria = new SelectList(dbContext.Maquinaria.ToList(), "idMaquina", "nombre");


                var mantenimientoExistente = dbContext.Mantenimiento.Find(mantenimiento.idMantenimiento);
                if (mantenimientoExistente == null)
                    return HttpNotFound();

                // actualizar los campos
                mantenimientoExistente.idMaquina = mantenimiento.idMaquina;
                mantenimientoExistente.fechaMantenimiento = mantenimiento.fechaMantenimiento;
                mantenimientoExistente.tipoCorrectivoPreventivo = mantenimiento.tipoCorrectivoPreventivo;
                mantenimientoExistente.descripcion = mantenimiento.descripcion;

                dbContext.SaveChanges();

                ViewBag.Mensaje = "Mantenimiento actualizado correctamente";
                return View(mantenimiento);
            }

                
        }
        [HttpGet]
        
        public ActionResult AgendaMantenimiento()
        {
            return View();
        }

        [HttpGet]
        
        public JsonResult ObtenerEventosMantenimiento()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var listaMantenimiento = dbContext.Mantenimiento.Include("Maquinaria").ToList();

                var eventos = listaMantenimiento.Select(m => new
                {
                    id = m.idMantenimiento,
                    title = m.Maquinaria.nombre + " - " + m.tipoCorrectivoPreventivo,
                    start = m.fechaMantenimiento?.ToString("yyyy-MM-dd"),
                    description = m.descripcion
                }).ToList();

                return Json(eventos, JsonRequestBehavior.AllowGet);
            }
        }


    }
}
    
   










