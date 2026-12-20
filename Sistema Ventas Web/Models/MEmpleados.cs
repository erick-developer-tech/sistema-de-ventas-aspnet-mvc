using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Sistema_Ventas_Web.Models
{
    public class MEmpleados
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del empleado es obligatorio")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 50 caracteres.")]
        [Display(Name = "Nombre del Empleado")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos del empleado son obligatorios")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 100 caracteres.")]
        [Display(Name = "Apellidos del Empleado")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El sexo del empleado es obligatorio")]
        [RegularExpression("^[MF]$", ErrorMessage = "El sexo debe ser 'M' o 'F'")]
        public string Sexo { get; set; }

        [Required(ErrorMessage = "La dirección del empleado es obligatoria")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Debe tener entre 5 y 200 caracteres.")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20, MinimumLength = 7, ErrorMessage = "Debe tener entre 7 y 20 caracteres.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Debe tener entre 5 y 100 caracteres.")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 50 caracteres.")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [Display(Name = "Contraseña")]
        public string contraseniaTexto { get; set; }

        public byte[] Contrasenia { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        [RegularExpression("^(Administrador|Gerente|Almacenista|Cajero)$", ErrorMessage = "Seleccione un rol válido.")]
        [Display(Name = "Privilegios del Sistema")]
        public string Rol { get; set; }

        public bool Activo { get; set; }
    }
}