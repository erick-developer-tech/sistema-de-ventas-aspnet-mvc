using Sistema_Ventas_Web.DAL;
using Sistema_Ventas_Web.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Sistema_Ventas_Web.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly DALProveedores _dal = new DALProveedores();

        [HttpGet]
        public ActionResult Index()
        {
            var lista = _dal.Listar();
            return View(lista);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MProveedores proveedor)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Registrar(proveedor))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo registrar el proveedor.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Correo", "Ya existe un proveedor registrado con ese correo (activo o inactivo).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }

            return View(proveedor);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MProveedores proveedor = _dal.Listar().FirstOrDefault(p => p.Id == id.Value);
            if (proveedor == null)
            {
                return HttpNotFound();
            }

            return View(proveedor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MProveedores proveedor)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Editar(proveedor))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo actualizar el proveedor. Verifique que siga activo.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Correo", "Ya existe otro proveedor registrado con ese correo (activo o inactivo).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                    }
                }
            }

            return View(proveedor);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MProveedores proveedor = _dal.Listar().FirstOrDefault(p => p.Id == id.Value);
            if (proveedor == null)
            {
                return HttpNotFound();
            }

            return View(proveedor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _dal.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}