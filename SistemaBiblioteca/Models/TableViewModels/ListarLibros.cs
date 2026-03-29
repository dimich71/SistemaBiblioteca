using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SistemaBiblioteca.Models.TableViewModels
{
    public class ListarLibros
    {
        public int LibroID{ get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Anio { get; set; }
        public string Genero { get; set; }
        public string RutaArchivo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}