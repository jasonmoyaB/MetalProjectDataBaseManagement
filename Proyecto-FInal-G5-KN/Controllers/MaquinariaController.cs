using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace Proyecto_FInal_G5_KN.Controllers
{
    public class MaquinariaController : Controller
    {
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult ConsultarMaquinaria()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var maquinariasEF = dbContext.Maquinaria.ToList();

                var maquinariasVM = maquinariasEF.Select(m => new Proyecto_FInal_G5_KN.Models.Maquinarias
                {
                    idMaquina = m.idMaquina,
                    nombre = m.nombre,
                    marca = m.marca,
                    estado = m.estado,
                    fechaAdquisicion = m.fechaAdquisicion ?? DateTime.MinValue
                }).ToList();

                return View(maquinariasVM);
            }
        }
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult RegistrarMaquinaria()
        {
            ViewBag.Estados = new List<SelectListItem>
    {
        new SelectListItem{Text= "Seleccione un estado", Value = "" },
        new SelectListItem{Text= "Disponible", Value = "Disponible" },
        new SelectListItem{Text= "En reparacion", Value = "En reparacion" },
        new SelectListItem{Text= "Dañada", Value = "Dañada" },
        new SelectListItem{Text= "No disponible", Value = "No disponible" }
    };

            return View();
        }

        [HttpPost]
        [FiltroAdministrador]
        public ActionResult RegistrarMaquinaria(Maquinarias maquinaria)
        {
            ViewBag.Estados = new List<SelectListItem>
    {
        new SelectListItem{Text= "Seleccione un estado", Value = "" },
        new SelectListItem{Text= "Disponible", Value = "Disponible" },
        new SelectListItem{Text= "En reparacion", Value = "En reparacion" },
        new SelectListItem{Text= "Dañada", Value = "Dañada" },
        new SelectListItem{Text= "No disponible", Value = "No disponible" }
    };

            if (!ModelState.IsValid)
            {
                return View(maquinaria);
            }

            using (var dbContext = new taller_picadoEntities())
            {
                bool maquinariaExiste = dbContext.Maquinaria.Any(m => m.nombre == maquinaria.nombre);

                if (maquinariaExiste)
                {
                    ViewBag.Error = "La maquinaria ya está registrada";
                    return View(maquinaria);
                }

                var nuevaMaquinaria = new Maquinaria
                {
                    nombre = maquinaria.nombre,
                    marca = maquinaria.marca,
                    estado = maquinaria.estado,
                    fechaAdquisicion = maquinaria.fechaAdquisicion
                };

                dbContext.Maquinaria.Add(nuevaMaquinaria);
                dbContext.SaveChanges();

                ViewBag.Mensaje = "Producto agregado correctamente";

                ModelState.Clear();  // Limpia el formulario

                return View();  // Regresa la vista vacía para un nuevo registro
            }
        }
        [HttpGet]
        [FiltroAdministrador]
        public ActionResult EditarMaquinaria(int id)
        {
            if (id <= 0)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            using (var dbContext = new taller_picadoEntities())
            {
                var entidad = dbContext.Maquinaria.Find(id);
                if (entidad == null)
                    return HttpNotFound();

                // Mapear entidad EF a tu modelo propio
                var modelo = new Proyecto_FInal_G5_KN.Models.Maquinarias
                {
                    idMaquina = entidad.idMaquina,
                    nombre = entidad.nombre,
                    marca = entidad.marca,
                    estado = entidad.estado,
                    fechaAdquisicion = (DateTime)entidad.fechaAdquisicion
                };

                ViewBag.Estados = new SelectList(new List<string>
        {
            "Disponible",
            "En reparacion",
            "Dañada",
            "No disponible"
        }, modelo.estado);

                return View(modelo);  // Mando solo mi modelo, no EF
            }
        }
        [HttpPost]
        [FiltroAdministrador]
        public ActionResult EditarMaquinaria(Maquinarias model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Estados = new SelectList(new List<string>
        {
            "Disponible",
            "En reparacion",
            "Dañada",
            "No disponible"
        }, model.estado);

                return View(model);
            }

            using (var dbContext = new taller_picadoEntities())
            {
                var entidad = dbContext.Maquinaria.Find(model.idMaquina);
                if (entidad == null)
                    return HttpNotFound();

                entidad.nombre = model.nombre;
                entidad.marca = model.marca;
                entidad.estado = model.estado;
                entidad.fechaAdquisicion = model.fechaAdquisicion;

                dbContext.SaveChanges();

                ViewBag.Mensaje = "Maquinaria actualizada correctamente";

                // Recarga la lista de estados para que el dropdown no falle
                ViewBag.Estados = new SelectList(new List<string>
        {
            "Disponible",
            "En reparacion",
            "Dañada",
            "No disponible"
        }, model.estado);

                // Devuelves la misma vista con el modelo actualizado y el mensaje
                return View(model);
            }
        }
    }
}


