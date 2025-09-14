using Proyecto_FInal_G5_KN.ActionFilters;
using Proyecto_FInal_G5_KN.EF;
using Proyecto_FInal_G5_KN.Models;
using Proyecto_FInal_G5_KN.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Web.Mvc;

namespace Proyecto_FInal_G5_KN.Controllers
{
    public class EmpleadoController : Controller
    {
        #region BUSCAR,REGUISTRAR Y ACTUALIZAR EMPLEADOS
        public ActionResult ConsultaEmpleados()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var empleados = dbContext.Empleados
                    .Select(e => new Models.EmpleadoVM
                    {
                        IdEmpleado = e.idEmpleado,
                        Nombre = e.nombre,
                        Puesto = e.puesto,
                        Celular = e.celular,
                        Correo = e.correo,
                        Salario = e.salario,
                        Cedula = e.cedula
                    })
                    .ToList();

                return View(empleados);
            }
        }


        [HttpPost]
        public ActionResult Registro(Empleados empleados)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                dbContext.Empleados.Add(empleados);
                dbContext.SaveChanges();
            }

            return RedirectToAction("RegistroEmpleados");
        }

        public ActionResult RegistroEmpleados()
        {
            return View();
        }




        [HttpPost]
        public ActionResult BuscarEmpleado(string cedula)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var empleado = dbContext.Empleados.FirstOrDefault(e => e.cedula == cedula);

                if (empleado != null)
                {
                    ViewBag.EmpleadoEdit = empleado;

                    var empleados = dbContext.Empleados
                        .Select(e => new Models.EmpleadoVM
                        {
                            IdEmpleado = e.idEmpleado,
                            Cedula = e.cedula,
                            Nombre = e.nombre,
                            Puesto = e.puesto,
                            Celular = e.celular,
                            Correo = e.correo,
                            Salario = e.salario
                        }).ToList();

                    return View("ConsultaEmpleados", empleados);
                }
            }

            TempData["Error"] = "Empleado no encontrado.";
            return RedirectToAction("ConsultaEmpleados");
        }

        [HttpPost]
        public ActionResult ActualizarEmpleado(int idEmpleado, string cedula, string nombre, string puesto, string celular, string correo, decimal salario)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var empleado = dbContext.Empleados.Find(idEmpleado);

                if (empleado != null)
                {
                    empleado.nombre = nombre;
                    empleado.puesto = puesto;
                    empleado.celular = celular;
                    empleado.correo = correo;
                    empleado.salario = salario;
                    empleado.cedula = cedula;
                    dbContext.SaveChanges();
                }
            }

            return RedirectToAction("ConsultaEmpleados");
        }
        #endregion

        #region AsignarTareas

        [HttpGet]
        

        public ActionResult ConsultarTareas()
        {
            if (Session["IdUsuario"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);
            string idRol = Session["IdRol"].ToString();

            using (var dbContext = new taller_picadoEntities())
            {
                var query = from t in dbContext.AsignarTarea
                            join u in dbContext.Usuarios on t.IdUsuario equals u.IdUsuario
                            select new AsignarTareas
                            {
                                idAsignarTarea = t.idAsignarTarea,
                                idUsuario = (int)(t.IdUsuario ?? 0),
                                descripcion = t.descripcion,
                                estado = t.estado ?? false,
                                fechaInicio = t.fechaInicio,
                                nombreUsuario = u.Nombre
                            };

                List<AsignarTareas> listaViewModel;

                if (idRol == "3")
                {
                    listaViewModel = query.ToList();
                }
                else if (idRol == "4")
                {
                    listaViewModel = query.Where(t => t.idUsuario == idUsuario).ToList();
                }
                else
                {
                    listaViewModel = new List<AsignarTareas>();
                }

                return View(listaViewModel);
            }
        }
        [HttpGet]
        public ActionResult AsignarTarea()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                // Traemos lista de usuarios para el dropdown
                ViewBag.Usuarios = new SelectList(dbContext.Usuarios.ToList(), "IdUsuario", "Nombre");
                return View(new AsignarTareas());
            }
        }

        [HttpPost]
        public ActionResult AsignarTarea(AsignarTareas asignarTareas)
        {
            using (var dbContext = new taller_picadoEntities())
            {
                ViewBag.Usuarios = new SelectList(dbContext.Usuarios.ToList(), "IdUsuario", "Nombre");

                if (!ModelState.IsValid)
                {
                    ViewBag.Error = "Por favor, complete todos los campos requeridos.";
                    return View(asignarTareas);
                }

                var nuevaTarea = new AsignarTarea
                {
                    IdUsuario = asignarTareas.idUsuario,
                    descripcion = asignarTareas.descripcion,
                    estado = asignarTareas.estado,
                    fechaInicio = asignarTareas.fechaInicio
                };

                dbContext.AsignarTarea.Add(nuevaTarea);
                dbContext.SaveChanges();

                ViewBag.Mensaje = "Tarea asignada con éxito.";


                var usuario = dbContext.Usuarios.FirstOrDefault(u => u.IdUsuario == asignarTareas.idUsuario);
                if (usuario != null && !string.IsNullOrWhiteSpace(usuario.Correo))
                {
                    string asunto = "📌 Nueva tarea asignada";

                    // Cuerpo del mensaje con diseño
                    StringBuilder mensaje = new StringBuilder();
                    mensaje.Append("<div style='font-family: Arial, sans-serif; background-color: #f0f0f0; padding: 20px;'>");
                    mensaje.Append("<div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1);'>");
                    mensaje.Append($"<h2 style='color: #1976D2;'>¡Hola {usuario.Nombre}!</h2>");
                    mensaje.Append("<p>Se te ha asignado una nueva tarea. A continuación los detalles:</p>");
                    mensaje.Append("<div style='background-color: #E3F2FD; padding: 15px; border-left: 5px solid #1976D2; border-radius: 5px; margin: 20px 0;'>");
                    mensaje.Append($"<p style='margin: 0; font-size: 16px;'><strong>Descripción:</strong> {nuevaTarea.descripcion}</p>");
                    mensaje.Append("</div>");
                    mensaje.Append("<p>Por favor, revisá tu panel de tareas para más información.</p>");
                   
                    mensaje.Append("<hr style='margin-top: 40px;'>");
                    mensaje.Append("<p style='font-size: 12px; color: #888888;'>Este es un mensaje automático. Por favor, no respondas.</p>");
                    mensaje.Append("</div></div>");

                    var utilitarios = new Utilitarios();
                    bool correoEnviado = utilitarios.EnviarCorreo(usuario.Correo, mensaje.ToString(), asunto);

                    ViewBag.Mensaje = correoEnviado
                        ? "Tarea asignada con éxito y correo enviado al usuario."
                        : "Tarea asignada con éxito, pero no se pudo enviar el correo.";
                }
                else
                {
                    ViewBag.Mensaje = "Tarea asignada con éxito, pero el usuario no tiene un correo registrado.";
                }

                return View(new AsignarTareas());
            }
        }




        [HttpGet]
        public ActionResult ConsultarTareaCalendario()
        {
            return View();
        }
        [HttpGet]
        public JsonResult ObtenerEventosTareas()
        {
            if (Session["IdUsuario"] == null || Session["IdRol"] == null)
            {
                return Json(new { success = false, message = "Sesión expirada" }, JsonRequestBehavior.AllowGet);
            }

            int idUsuario = Convert.ToInt32(Session["IdUsuario"]);
            string idRol = Session["IdRol"].ToString();

            using (var dbContext = new taller_picadoEntities())
            {
                var query = from t in dbContext.AsignarTarea
                            join u in dbContext.Usuarios on t.IdUsuario equals u.IdUsuario
                            select new
                            {
                                t.descripcion,
                                t.fechaInicio,
                                t.estado,
                                t.IdUsuario
                            };

                List<object> eventos;

                if (idRol == "3")
                {
                    eventos = query
                        .ToList()
                        .Select(t => new
                        {
                            title = (t.estado == true ? "[✔ Completado] " : "[⏳ Pendiente] ") + t.descripcion,
                            start = t.fechaInicio.ToString("yyyy-MM-ddTHH:mm:ss"),
                            t.estado,
                            description = t.descripcion,
                            idUsuario = t.IdUsuario
                        }).ToList<object>();
                }
                else if (idRol == "4")
                {
                    eventos = query
                        .Where(t => t.IdUsuario == idUsuario)
                        .ToList()
                        .Select(t => new
                        {
                            title = t.descripcion,
                            start = t.fechaInicio.ToString("yyyy-MM-ddTHH:mm:ss"),
                            t.estado,
                            description = t.descripcion,
                            idUsuario = t.IdUsuario
                        }).ToList<object>();
                }
                else
                {
                    eventos = new List<object>();
                }

                return Json(eventos, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        [HttpGet]
        public ActionResult EditarEstado(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            using (var db = new taller_picadoEntities())
            {
                var tareaEntity = db.AsignarTarea.FirstOrDefault(t => t.idAsignarTarea == id);
                if (tareaEntity == null)
                    return HttpNotFound();


                var tareaViewModel = new Proyecto_FInal_G5_KN.Models.AsignarTareas
                {
                    idAsignarTarea = tareaEntity.idAsignarTarea,
                    descripcion = tareaEntity.descripcion,
                    estado = tareaEntity.estado ?? false,
                };

                return View(tareaViewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarEstado(AsignarTareas model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (var db = new taller_picadoEntities())
            {
                var tarea = db.AsignarTarea.FirstOrDefault(t => t.idAsignarTarea == model.idAsignarTarea);
                if (tarea == null)
                    return HttpNotFound();

                tarea.descripcion = model.descripcion;
                tarea.estado = model.estado;
                db.SaveChanges();

                ViewBag.Mensaje = "Cambios guardados correctamente.";


                model = new AsignarTareas
                {
                    descripcion = tarea.descripcion,
                    idAsignarTarea = tarea.idAsignarTarea,
                    estado = (bool)tarea.estado

                };

                return View(model);
            }
        }



        [HttpGet]
        public ActionResult HorasExtras()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AgregarExtras(FormCollection form)
        {
            string cedulaInput = form["Cedula"];
            string horasInput = form["Horas"];
            string descripcion = form["Descripcion"];

            if (string.IsNullOrEmpty(cedulaInput) || string.IsNullOrEmpty(horasInput))
            {
                ViewBag.Error = "Debe ingresar la cédula y la cantidad de horas.";
                return View("HorasExtras");
            }

            if (!int.TryParse(cedulaInput, out int cedula))
            {
                ViewBag.Error = "La cédula debe ser un número válido.";
                return View("HorasExtras");
            }

            if (!decimal.TryParse(horasInput, out decimal cantidadHoras))
            {
                ViewBag.Error = "La cantidad de horas debe ser un número válido.";
                return View("HorasExtras");
            }

            using (var db = new taller_picadoEntities())

            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.CedulaFisica == cedula);
                if (usuario == null)
                {
                    ViewBag.Error = "No se encontró un usuario con la cédula ingresada.";
                    return View("HorasExtras");
                }

                
                var horasExtra = new HorasExtras

                {
                    IdUsuario = usuario.IdUsuario,
                    CantidadHoras = cantidadHoras,
                    Fecha = DateTime.Now,
                    Descripcion = descripcion
                };

                db.HorasExtras.Add(horasExtra);
                db.SaveChanges();

                ViewBag.Message = $"Horas extras registradas correctamente para el empleado {usuario.Nombre}.";
                return View("HorasExtras");
            }
        }

        
        [HttpGet]
        public ActionResult ConsultarHorasExtras()
        {
            return View();
        }

        [HttpGet]
        public ActionResult BuscarPorCedula(int cedula)
        {
            using (var db = new taller_picadoEntities())
            {
                var usuario = db.Usuarios.FirstOrDefault(u => u.CedulaFisica == cedula);

                if (usuario == null)
                {
                    return Json(new { error = "No se encontró el usuario" }, JsonRequestBehavior.AllowGet);
                }

                var horasExtras = db.HorasExtras
                    .Where(h => h.IdUsuario == usuario.IdUsuario)
                    .Select(h => new
                    {
                        h.IdHoraExtra,
                        h.CantidadHoras,
                        h.Fecha,
                        h.Descripcion,
                        CedulaFisica = h.Usuarios.CedulaFisica,
                        Nombre = h.Usuarios.Nombre
                    })
                    .ToList();

                return Json(horasExtras, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarHoraExtra(int id)
        {
            using (var db = new taller_picadoEntities())
            {
                var horaExtra = db.HorasExtras.FirstOrDefault(h => h.IdHoraExtra == id);
                if (horaExtra == null)
                {
                    return Json(new { success = false, message = "Registro no encontrado." });
                }

                db.HorasExtras.Remove(horaExtra);
                db.SaveChanges();

                return Json(new { success = true, message = "Registro eliminado correctamente." });
            }
        }
    }
}