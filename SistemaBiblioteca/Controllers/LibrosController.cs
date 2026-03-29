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
        private BibliotecaContext db = new BibliotecaContext();

 
        // GET: Libros (Lista)
 
        public ActionResult Index()
        {
            var libros = db.Libros.ToList();
            return View(libros);
        }

 
        // GET: Crear
 
        public ActionResult Create()
        {
            return View();
        }


        // POST: Crear

        [HttpPost]
        public ActionResult Create(Libro libro, HttpPostedFileBase Archivo)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorLibro"] = "Debes completar todos los campos obligatorios.";
                return View("Create", libro);
            }

            try
            {
                if (Archivo != null && Archivo.ContentLength > 0)
                {
                    string carpeta = Server.MapPath("~/Archivos/");
                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    string nombreArchivo = Path.GetFileName(Archivo.FileName);
                    string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                    Archivo.SaveAs(rutaCompleta);
                    libro.RutaArchivo = "~/Archivos/" + nombreArchivo;
                }

                db.Libros.Add(libro);
                db.SaveChanges();

                TempData["ExitoLibro"] = "El libro se agregó correctamente.";
                return RedirectToAction("Colecciones");
            }
            catch (Exception)
            {
                TempData["ErrorLibro"] = "Ocurrió un error al guardar el libro.";
                return View("Create", libro);
            }
        }

        public ActionResult Colecciones()
        {
            var libros = db.Libros.ToList();
            return View(libros);
        }


        // GET: Detalles

        public ActionResult Details(int id)
        {
            var libro = db.Libros.Find(id);
            if (libro == null)
                return HttpNotFound();

            return View(libro);
        }

 
        // GET: Editar
 
        public ActionResult Edit(int id)
        {
            var libro = db.Libros.Find(id);
            if (libro == null)
                return HttpNotFound();

            return View(libro);
        }

 
        // POST: Editar
 
        [HttpPost]
        public ActionResult Edit(Libro libro, HttpPostedFileBase Archivo)
        {
            if (ModelState.IsValid)
            {
                var libroDB = db.Libros.Find(libro.LibroID);

                if (libroDB == null)
                    return HttpNotFound();

                // Actualizar campos
                libroDB.Titulo = libro.Titulo;
                libroDB.Autor = libro.Autor;
                libroDB.Anio = libro.Anio;
                libroDB.Genero = libro.Genero;

                // Si sube nuevo archivo
                if (Archivo != null && Archivo.ContentLength > 0)
                {
                    string carpeta = Server.MapPath("~/Archivos/");
                    string nombreArchivo = Path.GetFileName(Archivo.FileName);
                    string rutaCompleta = Path.Combine(carpeta, nombreArchivo);

                    Archivo.SaveAs(rutaCompleta);

                    libroDB.RutaArchivo = "~/Archivos/" + nombreArchivo;
                }

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(libro);
        }

 
        // GET: Eliminar
 
        public ActionResult Delete(int id)
        {
            var libro = db.Libros.Find(id);
            if (libro == null)
                return HttpNotFound();

            return View(libro);
        }

 
        // POST: Confirmar eliminación
 
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var libro = db.Libros.Find(id);

            if (libro != null)
            {
                db.Libros.Remove(libro);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}