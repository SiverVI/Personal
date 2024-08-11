using Microsoft.AspNetCore.Mvc;
using RegistroViaticos.Aplicacion.ContextoUsuario;
using RegistroViaticos.Models;

namespace RegistroViaticos.Controllers
{
    public class InicioSesionController : SesionController
    {
        private readonly IServicioUsuarios servicioUsuarios;

        public InicioSesionController(IServicioUsuarios servicioUsuarios)
        {
            this.servicioUsuarios = servicioUsuarios;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string nombre, string contrasena)
        {
            try
            {
                var usuario = servicioUsuarios.ObtenerUsuario(nombre, contrasena);

                Usuario = usuario;

                return RedirectToAction("Index", "Home");

            }
            catch (UnauthorizedAccessException ex) 
            {
                ViewBag.Error = ex.Message;
                return View();
            }

            
        }
        public IActionResult CambiarContrasena() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult CambiarContrasena(string nombre, string contrasena, string nuevaContrasena) 
        {
            try
            {
                var resultado = servicioUsuarios.CambiarContrasena(nombre, contrasena, nuevaContrasena);
                ViewBag.Mensaje = resultado ? "Contraseña Actualizada" : "La contraseña no se pudo actualizar.";

                return RedirectToAction("Login");
            }
            catch (Exception ex) 
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}
