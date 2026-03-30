using SistemaBiblioteca.Helpers;
using SistemaBiblioteca.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace SistemaBiblioteca.Controllers
{
    public class AuthenticationController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string nombreUsuario, string contrasena)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
                {
                    TempData["MensajeError"] = "Usuario y contraseña son requeridos";
                    return RedirectToAction("Index", "Home");
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario);

                    if (usuario == null)
                    {
                        TempData["MensajeError"] = "El usuario no existe";
                        return RedirectToAction("Index", "Home");
                    }

                    if (usuario.Contrasena != contrasena)
                    {
                        TempData["MensajeError"] = "La contraseña es incorrecta";
                        return RedirectToAction("Index", "Home");
                    }

                    if (!usuario.Activo)
                    {
                        TempData["MensajeError"] = "El usuario está inactivo";
                        return RedirectToAction("Index", "Home");
                    }

                    FormsAuthentication.SetAuthCookie(usuario.NombreUsuario, false);
                    Session["UsuarioID"] = usuario.UsuarioID;
                    Session["NombreUsuario"] = usuario.NombreUsuario;

                    return RedirectToAction("ListarLibros", "Libros");
                }
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] = "Error: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }
    }
}
