using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_Ventas_Web.Models
{
    public class MVentas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione un empleado.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un empleado válido.")]
        [Display(Name = "Empleado")]
        public int EmpleadoId { get; set; }

        // Propiedad auxiliar del INNER JOIN (sin [Required] para no bloquear Create)
        [Display(Name = "Empleado")]
        public string NombreEmpleado { get; set; }

        [Required(ErrorMessage = "Seleccione un método de pago.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un método de pago válido.")]
        [Display(Name = "Método de Pago")]
        public int MetodoPagoId { get; set; }

        // Propiedad auxiliar del INNER JOIN
        [Display(Name = "Método de Pago")]
        public string MetodoPago { get; set; }

        [Display(Name = "Fecha y Hora")]
        public DateTime FechaHora { get; set; }

        public string Estado { get; set; }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal Total { get; set; }

        // Renglones de productos de la venta
        public List<MDetalleVentas> Detalles { get; set; } = new List<MDetalleVentas>();
    }
    // Clase para los renglones de productos de la venta
    public class MDetalleVentas 
    {
        public int Id { get; set; }
        public int VentaId { get; set; }

        [Display(Name = "Producto")]
        public int ProductoId { get; set; }

        // Propiedad auxiliar del INNER JOIN
        [Display(Name = "Producto")]
        public string NombreProducto { get; set; }

        public int Cantidad { get; set; }

        [Display(Name = "Precio Unitario")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal PrecioVenta { get; set; }

        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal Subtotal { get; set; }
    }
}