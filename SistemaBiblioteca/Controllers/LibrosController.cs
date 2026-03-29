using SistemaBiblioteca.Models;
using SistemaBiblioteca.Models.TableViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SistemaBiblioteca.Controllers
{
    public class LibrosController : Controller
    {
        //GET: Libros

        public ActionResult mantLibros()
        {
            List<ListarLibros> listLib = null;

            using (CRUDEntities db = new CRUDEntities())
            {
                listLib = (from lib in db.Libros
                           select new ListarLibros
                           {
                               LibroID = lib.LibroID,
                               Titulo = lib.Titulo,
                               Autor = lib.Autor,
                               Anio = lib.Anio,
                               Genero = lib.Genero,
                               RutaArchivo = lib.RutaArchivo,
                               FechaRegistro = lib.FechaRegistro
                           }).ToList();
            }

            return View(listLib);
        }



    }
}