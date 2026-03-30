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

        //GET
        [HttpGet]
        public ActionResult ListarLibros(int? pagina)
        {
            if (Session["NombreUsuario"] == null)
                return RedirectToAction("Index", "Home");

            int pageSize = 10; // Libros por página
            int pageNumber = pagina ?? 1;

            using (CRUDEntities db = new CRUDEntities())
            {
                var totalLibros = db.Libros.Count();
                var libros = (from lib in db.Libros
                             orderby lib.LibroID descending
                             select new ListarLibros
                             {
                                 LibroID = lib.LibroID,
                                 Titulo = lib.Titulo,
                                 Autor = lib.Autor,
                                 Anio = lib.Anio,
                                 Genero = lib.Genero,
                                 FechaRegistro = lib.FechaRegistro
                             }).Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize)
                              .ToList();

                ViewBag.PageNumber = pageNumber;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalPages = (int)Math.Ceiling((double)totalLibros / pageSize);
                ViewBag.TotalRecords = totalLibros;

                return View(libros);
            }
        }

        [HttpGet]
        public ActionResult ConsultarLibro(int id)
        {
            if (Session["NombreUsuario"] == null)
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var libro = db.Libros.Find(id);

                    if (libro == null)
                    {
                        return HttpNotFound();
                    }

                    var libroDetalle = new ListarLibros
                    {
                        LibroID = libro.LibroID,
                        Titulo = libro.Titulo,
                        Autor = libro.Autor,
                        Anio = libro.Anio,
                        Genero = libro.Genero,
                        FechaRegistro = libro.FechaRegistro
                    };

                    return View(libroDetalle);
                }
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error al consultar el libro: " + ex.Message;
                return RedirectToAction("ListarLibros");
            }
        }

        [HttpGet]
        public ActionResult EliminarLibro(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("ListarLibros");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var libro = db.Libros.Find(id);
                    if (libro != null)
                    {
                        db.Libros.Remove(libro);
                        db.SaveChanges();
                    }
                }

                return RedirectToAction("ListarLibros");
            }
            catch (Exception ex)
            {
                return RedirectToAction("ListarLibros");
            }
        }

        [HttpGet]
        public ActionResult AgregarLibro()
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("ListarLibros");

            return View();
        }

        [HttpGet]
        public ActionResult EditarLibro(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("ListarLibros");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var libro = db.Libros.Find(id);

                    if (libro == null)
                    {
                        return HttpNotFound();
                    }

                    var libroEditar = new AgregarLibro
                    {
                        LibroID = libro.LibroID,
                        Titulo = libro.Titulo,
                        Autor = libro.Autor,
                        Anio = libro.Anio,
                        Genero = libro.Genero
                    };

                    return View(libroEditar);
                }
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error al cargar el libro: " + ex.Message;
                return RedirectToAction("ListarLibros");
            }
        }

        //POST
        [HttpPost]
        public ActionResult EditarLibro(AgregarLibro lib)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("ListarLibros");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(lib);
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    var libro = db.Libros.Find(lib.LibroID);

                    if (libro == null)
                    {
                        ViewBag.ValorMensaje = 0;
                        ViewBag.MensajeProceso = "Libro no encontrado";
                        return View(lib);
                    }

                    libro.Titulo = lib.Titulo.ToUpper();
                    libro.Autor = lib.Autor.ToUpper();
                    libro.Anio = lib.Anio;
                    libro.Genero = lib.Genero;

                    // Procesar archivo PDF si se cargó uno nuevo
                    if (lib.ArchivoLibro != null && lib.ArchivoLibro.ContentLength > 0)
                    {
                        if (!ValidarArchivoPDF(lib.ArchivoLibro))
                        {
                            ViewBag.ValorMensaje = 0;
                            ViewBag.MensajeProceso = "El archivo debe ser un PDF válido (máximo 10MB)";
                            return View(lib);
                        }

                        byte[] contenidoArchivo = new byte[lib.ArchivoLibro.ContentLength];
                        lib.ArchivoLibro.InputStream.Read(contenidoArchivo, 0, lib.ArchivoLibro.ContentLength);
                        libro.Contenido = contenidoArchivo;
                    }

                    db.SaveChanges();

                    ViewBag.ValorMensaje = 1;
                    ViewBag.MensajeProceso = "Libro actualizado correctamente";
                }

                return View(lib);
            }
            catch (Exception ex)
            {
                ViewBag.ValorMensaje = 0;
                ViewBag.MensajeProceso = "Falló al actualizar el libro: " + ex.Message;
                return View(lib);
            }
        }

        [HttpPost]
        public ActionResult AgregarLibro(AgregarLibro lib)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("ListarLibros");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(lib);
                }

                // Validar que se cargó un archivo
                if (lib.ArchivoLibro == null || lib.ArchivoLibro.ContentLength == 0)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "Debe cargar un archivo PDF";
                    return View(lib);
                }

                // Validar que sea PDF
                if (!ValidarArchivoPDF(lib.ArchivoLibro))
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "El archivo debe ser un PDF válido (máximo 10MB)";
                    return View(lib);
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    Libros libro = new Libros();

                    libro.Titulo = lib.Titulo.ToUpper();
                    libro.Autor = lib.Autor.ToUpper();
                    libro.Anio = lib.Anio;
                    libro.Genero = lib.Genero;
                    libro.FechaRegistro = DateTime.Now;

                    // Leer el contenido del archivo
                    byte[] contenidoArchivo = new byte[lib.ArchivoLibro.ContentLength];
                    lib.ArchivoLibro.InputStream.Read(contenidoArchivo, 0, lib.ArchivoLibro.ContentLength);
                    libro.Contenido = contenidoArchivo;

                    db.Libros.Add(libro);

                    db.SaveChanges();

                    ViewBag.ValorMensaje = 1;
                    ViewBag.MensajeProceso = "Libro agregado correctamente";
                }

                return View(lib);
            }
            catch (Exception ex)
            {
                ViewBag.ValorMensaje = 0;
                ViewBag.MensajeProceso = "Falló al agregar el libro: " + ex.Message;

                return View(lib);
            }
        }

        [HttpGet]
        public ActionResult DescargarPDF(int id)
        {
            if (Session["NombreUsuario"] == null)
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var libro = db.Libros.Find(id);

                    if (libro == null || libro.Contenido == null || libro.Contenido.Length == 0)
                    {
                        return HttpNotFound();
                    }

                    // Generar nombre de archivo seguro
                    string nombreArchivo = libro.Titulo.Replace(" ", "_").Replace("/", "_") + ".pdf";

                    return File(libro.Contenido, "application/pdf", nombreArchivo);
                }
            }
            catch (Exception ex)
            {
                return HttpNotFound();
            }
        }

        private bool ValidarArchivoPDF(HttpPostedFileBase archivo)
        {
            // Verificar tamaño máximo (10 MB)
            if (archivo.ContentLength > 10 * 1024 * 1024)
            {
                return false;
            }

            // Verificar extensión
            string extension = Path.GetExtension(archivo.FileName).ToLower();
            if (extension != ".pdf")
            {
                return false;
            }

            return true;
        }
    }
}