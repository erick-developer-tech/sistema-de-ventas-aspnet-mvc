using Sistema_Ventas_Web.DAL;
using Sistema_Ventas_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net;

namespace Sistema_Ventas_Web.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly DALEmpleados dal = new DALEmpleados();

        [HttpGet]
        public ActionResult Index(string buscar)
        {
            var lista = string.IsNullOrWhiteSpace(buscar)
                ? dal.Listar()
                : dal.BuscarPorNombre(buscar.Trim());

            ViewBag.Buscar = buscar;
            return View(lista);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MEmpleados empleados)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (dal.Registrar(empleados))
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo registrar el empleado.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        if (ex.Message.Contains("UQ_Empleados_Correo"))
                        {
                            ModelState.AddModelError("Correo", "Ya existe un empleado con ese correo (activo o inactivo).");
                        }
                        else if (ex.Message.Contains("UQ_Empleados_Usuario"))
                        {
                            ModelState.AddModelError("Usuario", "Ya existe un empleado con ese nombre de usuario (activo o inactivo).");
                        }
                        else
                        {
                            ModelState.AddModelError("", "Ya existe un empleado con ese correo o usuario (activo o inactivo).");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }
            return View(empleados);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MEmpleados empleados = dal.Listar().FirstOrDefault(e => e.Id == id.Value);
            if (empleados == null)
            {
                return HttpNotFound();
            }
            return View(empleados);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MEmpleados empleados)
        {
            ModelState.Remove("Usuario");
            ModelState.Remove("contraseniaTexto");
            if (ModelState.IsValid)
            {
                try
                {
                    if (dal.Actualizar(empleados))
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo actualizar el empleado.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Correo", "Ya existe un empleado con ese correo (activo o inactivo).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }
            return View(empleados);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MEmpleados empleados = dal.Listar().FirstOrDefault(e => e.Id == id.Value);
            if (empleados == null)
            {
                return HttpNotFound();
            }
            return View(empleados);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            dal.Eliminar(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult UpdateLogin(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MEmpleados empleados = dal.Listar().FirstOrDefault(e => e.Id == id.Value);
            if (empleados == null)
            {
                return HttpNotFound();
            }
            return View(empleados);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLogin(MEmpleados empleados)
        {
            ModelState.Remove("Nombre");
            ModelState.Remove("Apellidos");
            ModelState.Remove("Sexo");
            ModelState.Remove("Direccion");
            ModelState.Remove("Telefono");
            ModelState.Remove("Correo");
            ModelState.Remove("Rol");
            if (ModelState.IsValid)
            {
                try
                {
                    if (dal.ActualizarCredenciales(empleados))
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo actualizar las credenciales del empleado.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Usuario", "Ya existe un empleado con ese nombre de usuario (activo o inactivo).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al actualizar las credenciales de usuario.");
                    }
                }
            }
            return View(empleados);
        }
    }
}