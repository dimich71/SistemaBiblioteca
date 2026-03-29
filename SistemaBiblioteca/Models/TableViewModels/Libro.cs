using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SistemaBiblioteca.Models.TableViewModels
{
    public class Libro
    {
        [Key]
        public int LibroID { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Autor")]
        public string Autor { get; set; }

        [Required]
        [Display(Name = "Año")]
        [Range(1, 3000, ErrorMessage = "Ingrese un año válido")]
        public int Anio { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Género")]
        public string Genero { get; set; }

        [StringLength(300)]
        [Display(Name = "Ruta del archivo")]
        public string RutaArchivo { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; }
    }
}