using SistemaBiblioteca.Models.TableViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SistemaBiblioteca.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult Registro()
        {
            return View();
        }

        public ActionResult Colecciones()
        {
            using (var db = new BibliotecaContext())
            {
                var libros = db.Libros.ToList();
                return View(libros);
            }
        }

        public ActionResult AgregarLibro()
        {
            return View();
        }
    }
}