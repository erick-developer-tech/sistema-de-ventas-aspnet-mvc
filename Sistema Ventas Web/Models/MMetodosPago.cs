using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_Ventas_Web.Models
{
    public class MMetodosPago
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del método de pago es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
        [Display(Name = "Método de Pago")]
        public string Metodo { get; set; }

        public bool Activo { get; set; }
    }
}