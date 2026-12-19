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
    public class CategoriasController : Controller
    {
        private readonly DALCategorias _dal = new DALCategorias();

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
        public ActionResult Create(MCategorias categoria)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Registrar(categoria))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo registrar la categoría.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Nombre", "Ya existe una categoría registrada con ese nombre (activa o inactiva).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }

            return View(categoria);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MCategorias categoria = _dal.Listar().FirstOrDefault(c => c.Id == id.Value);
            if (categoria == null)
            {
                return HttpNotFound();
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MCategorias categoria)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Editar(categoria))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo actualizar la categoría. Verifique que siga activa.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Nombre", "Ya existe otra categoría registrada con ese nombre (activa o inactiva).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                    }
                }
            }

            return View(categoria);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MCategorias categoria = _dal.Listar().FirstOrDefault(c => c.Id == id.Value);
            if (categoria == null)
            {
                return HttpNotFound();
            }

            return View(categoria);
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