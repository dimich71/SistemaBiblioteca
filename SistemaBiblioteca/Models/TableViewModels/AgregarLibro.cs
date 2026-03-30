using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SistemaBiblioteca.Models.TableViewModels
{
    public class AgregarLibro
    {
        public int LibroID { get; set; }

        [Required]
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Required]
        [Display(Name = "Autor")]
        public string Autor { get; set; }

        [Required]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required]
        [Display(Name = "Género")]
        public string Genero { get; set; }

        [Display(Name = "Archivo PDF")]
        public HttpPostedFileBase ArchivoLibro { get; set; }
    }
}