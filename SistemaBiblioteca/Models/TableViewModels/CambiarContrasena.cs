using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SistemaBiblioteca.Models.TableViewModels
{
    public class CambiarContrasena
    {
        public int UsuarioID { get; set; }

        [Required]
        [Display(Name = "Nueva Contraseña")]
        public string Contrasena { get; set; }

        [Required]
        [Display(Name = "Confirmar Contraseña")]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContrasena { get; set; }
    }
}
