using Microsoft.AspNetCore.Mvc;
using RegistroViaticos.Models;
using System.Diagnostics;

namespace RegistroViaticos.Controllers
{
    public class HomeController : SesionController
    {

        public IActionResult Index()
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
