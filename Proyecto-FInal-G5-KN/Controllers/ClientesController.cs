using Proyecto_FInal_G5_KN.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Proyecto_FInal_G5_KN.Models;
using System.Data.Entity;


namespace Proyecto_FInal_G5_KN.Controllers
{
    public class ClientesController : Controller
    {
        [HttpGet]
        public ActionResult RegistrarClientes()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegistrarClientes(Models.Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            using (var dbContext = new taller_picadoEntities())
            {

                bool clienteExiste = dbContext.Clientes.Any(c => c.cedula == cliente.cedula);

                if (clienteExiste)
                {
                    ViewBag.Error = "El cliente ya está registrado";
                    return View(cliente);
                }

                var nuevoCliente = new EF.Clientes
                {
                    nombre = cliente.nombre,
                    cedula = cliente.cedula,
                    celular = cliente.celular,
                    correo = cliente.correo
                };

                dbContext.Clientes.Add(nuevoCliente);
                dbContext.SaveChanges();

                ViewBag.Mensaje = "Cliente agregado correctamente";

                ModelState.Clear();

                return View();
            }
        }

        [HttpGet]
        public ActionResult ConsultarClientes()
        {
            using (var dbContext = new taller_picadoEntities())
            {
                var clientesEF = dbContext.Clientes.ToList();

                var clientesVM = clientesEF.Select(c => new Proyecto_FInal_G5_KN.Models.Cliente
                {
                    idCliente = c.idCliente,
                    nombre = c.nombre,
                    cedula = c.cedula,
                    celular = c.celular,
                    correo = c.correo

                }).ToList();

                return View(clientesVM);
            }
        }
        [HttpGet]
        public ActionResult EditarClientes(int id)
        {
            using (var dbContext = new taller_picadoEntities())
            {

                var cliente = dbContext.Clientes.Find(id);
                if (cliente == null)
                    return HttpNotFound();


                var model = new Proyecto_FInal_G5_KN.Models.Cliente
                {
                    idCliente = cliente.idCliente,
                    nombre = cliente.nombre,
                    cedula = cliente.cedula,
                    celular = cliente.celular,
                    correo = cliente.correo
                };

                return View(model);
            }
        }

        [HttpPost]
        public ActionResult EditarClientes(Proyecto_FInal_G5_KN.Models.Cliente cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            using (var dbContext = new taller_picadoEntities())
            {

                var clienteExistente = dbContext.Clientes.Find(cliente.idCliente);
                if (clienteExistente == null)
                    return HttpNotFound();


                clienteExistente.nombre = cliente.nombre;
                clienteExistente.cedula = cliente.cedula;
                clienteExistente.celular = cliente.celular;
                clienteExistente.correo = cliente.correo;

                dbContext.SaveChanges();

                ViewBag.Mensaje = "Cliente actualizado correctamente";
                return View(cliente);
            }
        }
    }
}



