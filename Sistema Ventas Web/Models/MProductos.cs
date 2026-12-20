using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_Ventas_Web.Models
{
    public class MProductos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        // Propiedad auxiliar
        [Display(Name = "Categoría")]
        public string NombreCategoria { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 50 caracteres.")]
        [Display(Name = "Producto")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio de costo es obligatorio.")]
        [Range(0, 99999999.99, ErrorMessage = "El precio de costo debe estar entre 0 y 99,999,999.99.")]
        [Display(Name = "Precio de Costo")]
        public decimal PrecioCosto { get; set; }

        [Required(ErrorMessage = "El precio de venta es obligatorio.")]
        [Range(0, 99999999.99, ErrorMessage = "El precio de venta debe estar entre 0 y 99,999,999.99.")]
        [Display(Name = "Precio de Venta")]
        public decimal PrecioVenta { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        public bool Activo { get; set; }
    }
}