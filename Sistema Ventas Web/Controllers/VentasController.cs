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
    public class VentasController : Controller
    {
        private readonly DALVentas dal = new DALVentas();
        private readonly DALEmpleados dalEmpleados = new DALEmpleados();
        private readonly DALMetodosPago dalMetodosPago = new DALMetodosPago();
        private readonly DALProductos dalProductos = new DALProductos();

        // Carga las listas desplegables para Create
        private void CargarCombos(int? empleadoId = null, int? metodoPagoId = null)
        {
            var empleados = dalEmpleados.Listar()
                .Select(e => new
                {
                    e.Id,
                    NombreCompleto = e.Nombre + " " + e.Apellidos
                })
                .ToList();

            ViewBag.Empleados = new SelectList(empleados, "Id", "NombreCompleto", empleadoId);
            ViewBag.MetodosPago = new SelectList(dalMetodosPago.Listar(), "Id", "Metodo", metodoPagoId);

            // Solo productos con stock disponible para vender
            ViewBag.Productos = dalProductos.Listar().Where(p => p.Stock > 0).ToList();
        }

        // GET: /Ventas (con filtro opcional por rango de fechas)
        [HttpGet]
        public ActionResult Index(DateTime? fechaInicio, DateTime? fechaFin)
        {
            List<MVentas> lista;

            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                if (fechaInicio.Value.Date > fechaFin.Value.Date)
                {
                    ViewBag.Error = "La fecha inicial no puede ser mayor que la fecha final.";
                    lista = dal.Listar();
                }
                else
                {
                    lista = dal.BuscarPorFechas(fechaInicio.Value, fechaFin.Value);
                }
            }
            else
            {
                lista = dal.Listar();
            }

            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd");
            return View(lista);
        }

        // GET: /Ventas/Details/5
        [HttpGet]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MVentas venta = dal.Listar().FirstOrDefault(v => v.Id == id.Value);
            if (venta == null)
            {
                return HttpNotFound();
            }

            venta.Detalles = dal.ListarDetalles(id.Value);
            return View(venta);
        }

        // GET: /Ventas/Create
        [HttpGet]
        public ActionResult Create()
        {
            CargarCombos();
            return View(new MVentas());
        }

        // POST: /Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MVentas venta)
        {
            // 1. Limpiar filas vacías y agrupar productos repetidos (evita choque con UNIQUE VentaId+ProductoId)
            var detallesValidos = (venta.Detalles ?? new List<MDetalleVentas>())
                .Where(d => d.ProductoId > 0 && d.Cantidad > 0)
                .GroupBy(d => d.ProductoId)
                .Select(g => new MDetalleVentas
                {
                    ProductoId = g.Key,
                    Cantidad = g.Sum(x => x.Cantidad)
                })
                .ToList();

            if (detallesValidos.Count == 0)
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto con cantidad mayor a 0.");
            }

            if (ModelState.IsValid)
            {
                // 2. Consultar precios y stock reales en SQL Server (no confiar en precios del navegador)
                var productosBD = dalProductos.Listar();

                foreach (var item in detallesValidos)
                {
                    var producto = productosBD.FirstOrDefault(p => p.Id == item.ProductoId);
                    if (producto == null)
                    {
                        ModelState.AddModelError("", "Uno de los productos seleccionados no existe o está inactivo.");
                        CargarCombos(venta.EmpleadoId, venta.MetodoPagoId);
                        return View(venta);
                    }

                    if (item.Cantidad > producto.Stock)
                    {
                        ModelState.AddModelError("", $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}.");
                        CargarCombos(venta.EmpleadoId, venta.MetodoPagoId);
                        return View(venta);
                    }

                    item.PrecioVenta = producto.PrecioVenta;
                    item.Subtotal = item.Cantidad * item.PrecioVenta;
                }

                // 3. Asignar detalles y calcular el total real en el servidor
                venta.Detalles = detallesValidos;
                venta.Total = venta.Detalles.Sum(d => d.Subtotal);

                try
                {
                    dal.Registrar(venta);
                    return RedirectToAction("Index");
                }
                catch (SqlException ex)
                {
                    ModelState.AddModelError("", "Error en la base de datos: " + ex.Message);
                }
            }

            CargarCombos(venta.EmpleadoId, venta.MetodoPagoId);
            return View(venta);
        }

        // GET: /Ventas/Delete/5
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            MVentas venta = dal.Listar().FirstOrDefault(v => v.Id == id.Value);
            if (venta == null)
            {
                return HttpNotFound();
            }

            // Cargar detalles para mostrar qué productos regresarán al stock al eliminar
            venta.Detalles = dal.ListarDetalles(id.Value);
            return View(venta);
        }

        // POST: /Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            dal.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}