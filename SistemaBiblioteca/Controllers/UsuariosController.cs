using SistemaBiblioteca.Models;
using SistemaBiblioteca.Models.TableViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace SistemaBiblioteca.Controllers
{
    public class UsuariosController : Controller
    {
        //GET
        [HttpGet]
        public ActionResult ListarUsuarios(int? pagina, string buscar)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            int pageSize = 10; // Usuarios por página
            int pageNumber = pagina ?? 1;

            using (CRUDEntities db = new CRUDEntities())
            {
                // Filtrar por búsqueda si existe
                var query = db.Usuarios.AsQueryable();
                
                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    query = query.Where(u => u.NombreUsuario.Contains(buscar));
                }

                var totalUsuarios = query.Count();
                var usuarios = (from u in query
                               orderby u.UsuarioID descending
                               select new ListarUsuarios
                               {
                                   UsuarioID = u.UsuarioID,
                                   NombreUsuario = u.NombreUsuario,
                                   FechaCreacion = u.FechaCreacion,
                                   Activo = u.Activo
                               }).Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

                ViewBag.PageNumber = pageNumber;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalPages = (int)Math.Ceiling((double)totalUsuarios / pageSize);
                ViewBag.TotalRecords = totalUsuarios;
                ViewBag.Buscar = buscar;

                return View(usuarios);
            }
        }

        [HttpGet]
        public ActionResult ConsultarUsuario(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.Find(id);

                    if (usuario == null)
                    {
                        return HttpNotFound();
                    }

                    var usuarioDetalle = new ListarUsuarios
                    {
                        UsuarioID = usuario.UsuarioID,
                        NombreUsuario = usuario.NombreUsuario,
                        FechaCreacion = usuario.FechaCreacion,
                        Activo = usuario.Activo
                    };

                    return View(usuarioDetalle);
                }
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error al consultar el usuario: " + ex.Message;
                return RedirectToAction("ListarUsuarios");
            }
        }

        [HttpGet]
        public ActionResult EliminarUsuario(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.Find(id);
                    if (usuario != null)
                    {
                        db.Usuarios.Remove(usuario);
                        db.SaveChanges();
                    }
                }

                return RedirectToAction("ListarUsuarios");
            }
            catch (Exception ex)
            {
                return RedirectToAction("ListarUsuarios");
            }
        }

        [HttpGet]
        public ActionResult AgregarUsuario()
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpGet]
        public ActionResult EditarUsuario(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.Find(id);

                    if (usuario == null)
                    {
                        return HttpNotFound();
                    }

                    var usuarioEditar = new EditarUsuario
                    {
                        UsuarioID = usuario.UsuarioID,
                        NombreUsuario = usuario.NombreUsuario,
                        Activo = usuario.Activo
                    };

                    return View(usuarioEditar);
                }
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error al cargar el usuario: " + ex.Message;
                return RedirectToAction("ListarUsuarios");
            }
        }

        [HttpGet]
        public ActionResult CambiarContrasena(int id)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.Find(id);
                    if (usuario == null)
                    {
                        return HttpNotFound();
                    }

                    var modelo = new CambiarContrasena { UsuarioID = id };
                    return View(modelo);
                }
            }
            catch (Exception ex)
            {
                ViewBag.MensajeProceso = "Error: " + ex.Message;
                return RedirectToAction("ListarUsuarios");
            }
        }

        //POST
        [HttpPost]
        public ActionResult CambiarContrasena(CambiarContrasena modelo)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                if (modelo.Contrasena != modelo.ConfirmarContrasena)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "Las contraseñas no coinciden";
                    return View(modelo);
                }

                if (string.IsNullOrWhiteSpace(modelo.Contrasena) || modelo.Contrasena.Length < 4)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "La contraseña debe tener al menos 4 caracteres";
                    return View(modelo);
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuario = db.Usuarios.Find(modelo.UsuarioID);
                    if (usuario == null)
                    {
                        ViewBag.ValorMensaje = 0;
                        ViewBag.MensajeProceso = "Usuario no encontrado";
                        return View(modelo);
                    }

                    usuario.Contrasena = modelo.Contrasena;
                    db.SaveChanges();

                    ViewBag.ValorMensaje = 1;
                    ViewBag.MensajeProceso = "Contraseña actualizada correctamente";
                }

                return View(modelo);
            }
            catch (Exception ex)
            {
                ViewBag.ValorMensaje = 0;
                ViewBag.MensajeProceso = "Error: " + ex.Message;
                return View(modelo);
            }
        }

        [HttpPost]
        public ActionResult EditarUsuario(EditarUsuario usuario)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(usuario);
                }

                if (string.IsNullOrWhiteSpace(usuario.Contrasena))
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "Debe ingresar una contraseña";
                    return View(usuario);
                }

                if (usuario.Contrasena.Length < 4)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "La contraseña debe tener al menos 4 caracteres";
                    return View(usuario);
                }

                if (usuario.Contrasena != usuario.ConfirmarContrasena)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "Las contraseñas no coinciden";
                    return View(usuario);
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuarioExistente = db.Usuarios.Find(usuario.UsuarioID);

                    if (usuarioExistente == null)
                    {
                        ViewBag.ValorMensaje = 0;
                        ViewBag.MensajeProceso = "Usuario no encontrado";
                        return View(usuario);
                    }

                    usuarioExistente.NombreUsuario = usuario.NombreUsuario;
                    usuarioExistente.Contrasena = usuario.Contrasena;
                    usuarioExistente.Activo = usuario.Activo;

                    db.SaveChanges();

                    ViewBag.ValorMensaje = 1;
                    ViewBag.MensajeProceso = "Usuario actualizado correctamente";
                }

                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.ValorMensaje = 0;
                ViewBag.MensajeProceso = "Falló al actualizar el usuario: " + ex.Message;
                return View(usuario);
            }
        }

        [HttpPost]
        public ActionResult AgregarUsuario(AgregarUsuario usuario)
        {
            if (Session["NombreUsuario"]?.ToString() != "admin")
                return RedirectToAction("Index", "Home");

            try
            {
                if (!ModelState.IsValid)
                {
                    return View(usuario);
                }

                if (string.IsNullOrWhiteSpace(usuario.Contrasena) || usuario.Contrasena.Length < 4)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "La contraseña debe tener al menos 4 caracteres";
                    return View(usuario);
                }

                if (usuario.Contrasena != usuario.ConfirmarContrasena)
                {
                    ViewBag.ValorMensaje = 0;
                    ViewBag.MensajeProceso = "Las contraseñas no coinciden";
                    return View(usuario);
                }

                using (CRUDEntities db = new CRUDEntities())
                {
                    var usuarioExistente = db.Usuarios.FirstOrDefault(u => u.NombreUsuario == usuario.NombreUsuario);
                    if (usuarioExistente != null)
                    {
                        ViewBag.ValorMensaje = 0;
                        ViewBag.MensajeProceso = "El nombre de usuario ya está registrado";
                        return View(usuario);
                    }

                    Usuarios nuevoUsuario = new Usuarios();
                    nuevoUsuario.NombreUsuario = usuario.NombreUsuario;
                    nuevoUsuario.Contrasena = usuario.Contrasena;
                    nuevoUsuario.Activo = usuario.Activo;
                    nuevoUsuario.FechaCreacion = DateTime.Now;

                    db.Usuarios.Add(nuevoUsuario);
                    db.SaveChanges();

                    ViewBag.ValorMensaje = 1;
                    ViewBag.MensajeProceso = "Usuario agregado correctamente";
                }

                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.ValorMensaje = 0;
                ViewBag.MensajeProceso = "Falló al agregar el usuario: " + ex.Message;
                return View(usuario);
            }
        }
    }
}