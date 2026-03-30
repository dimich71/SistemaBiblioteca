using SistemaBiblioteca.Models;
using SistemaBiblioteca.Models.TableViewModels;
using System;
using System.Linq;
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

        [HttpGet]
        public ActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro(AgregarUsuario modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            if (string.IsNullOrWhiteSpace(modelo.Contrasena) || modelo.Contrasena.Length < 4)
            {
                ViewBag.MensajeProceso = "La contraseña debe tener al menos 4 caracteres";
                return View(modelo);
            }

            if (modelo.Contrasena != modelo.ConfirmarContrasena)
            {
                ViewBag.MensajeProceso = "Las contraseñas no coinciden";
                return View(modelo);
            }

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var existente = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == modelo.NombreUsuario);
                    if (existente != null)
                    {
                        ViewBag.MensajeProceso = "El nombre de usuario ya está en uso";
                        return View(modelo);
                    }

                    Usuarios nuevoUsuario = new Usuarios();
                    nuevoUsuario.NombreUsuario = modelo.NombreUsuario;
                    nuevoUsuario.Contrasena = modelo.Contrasena;
                    nuevoUsuario.Activo = true;
                    nuevoUsuario.FechaCreacion = DateTime.Now;

                    db.Usuarios.Add(nuevoUsuario);
                    db.SaveChanges();
                }

                TempData["MensajeExito"] = "Registro exitoso. Ahora puedes iniciar sesión.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error al registrar: " + ex.Message;
                return View(modelo);
            }
        }

        public ActionResult AgregarLibro()
        {
            return View();
        }

        public ActionResult Colecciones()
        {
            return View();
        }
    }
}