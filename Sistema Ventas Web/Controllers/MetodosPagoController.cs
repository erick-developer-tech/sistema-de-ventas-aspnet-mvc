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
    public class MetodosPagoController : Controller
    {
        private readonly DALMetodosPago dal = new DALMetodosPago();

        [HttpGet]
        public ActionResult Index()
        {
            var lista = dal.Listar();
            return View(lista);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MMetodosPago metodoPago)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (dal.Registrar(metodoPago))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo registrar el método de pago.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Metodo", "El método de pago ya existe.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }
            return View(metodoPago);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MMetodosPago metodo = dal.Listar().FirstOrDefault(m => m.Id == id.Value);

            if (metodo == null)
            {
                return HttpNotFound();
            }
            return View(metodo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MMetodosPago metodoPago)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (dal.Editar(metodoPago))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo actualizar el método de pago. Verifique que siga activo.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Metodo", "Ya existe otro método de pago registrado con ese nombre (activa o inactiva).");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }
            return View(metodoPago);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MMetodosPago metodo = dal.Listar().FirstOrDefault(m => m.Id == id.Value);

            if (metodo == null)
            {
                return HttpNotFound();
            }
            return View(metodo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            dal.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}