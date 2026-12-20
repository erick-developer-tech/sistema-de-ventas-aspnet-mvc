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
    public class ProductosController : Controller
    {
        private readonly DALProductos _dal = new DALProductos();
        private readonly DALCategorias _dalCategorias = new DALCategorias();

        private void CargarCategorias(int? categoriaId = null)
        {
            ViewBag.Categorias = new SelectList(_dalCategorias.Listar(), "Id", "Nombre", categoriaId);
        }

        [HttpGet]
        public ActionResult Index(string buscar)
        {
            var lista = string.IsNullOrWhiteSpace(buscar)
                ? _dal.Listar()
                : _dal.BuscarPorNombre(buscar.Trim());

            ViewBag.Buscar = buscar;
            return View(lista);
        }

        [HttpGet]
        public ActionResult Create()
        {
            CargarCategorias();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MProductos producto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Registrar(producto))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo registrar el producto.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Nombre", "Ya existe un producto registrado con ese nombre (activo o inactivo).");
                    }
                    else if (ex.Number == 547)
                    {
                        ModelState.AddModelError("", "Verifique que la categoría seleccionada exista y que los precios y el stock no sean negativos.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                    }
                }
            }

            CargarCategorias(producto.CategoriaId);
            return View(producto);
        }

        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MProductos producto = _dal.Listar().FirstOrDefault(p => p.Id == id.Value);
            if (producto == null)
            {
                return HttpNotFound();
            }

            CargarCategorias(producto.CategoriaId);
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MProductos producto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_dal.Editar(producto))
                    {
                        return RedirectToAction("Index");
                    }
                    ModelState.AddModelError("", "No se pudo actualizar el producto. Verifique que siga activo.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        ModelState.AddModelError("Nombre", "Ya existe otro producto registrado con ese nombre (activo o inactivo).");
                    }
                    else if (ex.Number == 547)
                    {
                        ModelState.AddModelError("", "Verifique que la categoría seleccionada exista y que los precios y el stock no sean negativos.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                    }
                }
            }

            CargarCategorias(producto.CategoriaId);
            return View(producto);
        }

        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MProductos producto = _dal.Listar().FirstOrDefault(p => p.Id == id.Value);
            if (producto == null)
            {
                return HttpNotFound();
            }

            return View(producto);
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