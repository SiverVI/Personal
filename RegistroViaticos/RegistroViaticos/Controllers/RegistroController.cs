using Microsoft.AspNetCore.Mvc;
using RegistroViaticos.Aplicacion.Comun;
using RegistroViaticos.Aplicacion.ContextoComprobante;
using RegistroViaticos.Aplicacion.ContextoReintegro;
using RegistroViaticos.Aplicacion.ContextoViaticos;
using RegistroViaticos.Dominio.ContextoComprobante;
using RegistroViaticos.Dominio.ContextoReintegro;
using RegistroViaticos.Dominio.ContextoViaticos;
using RegistroViaticos.Models;

namespace RegistroViaticos.Controllers
{
    public class RegistroController : SesionController
    {
        private readonly IServicioViaticos servicioViaticos;
        private readonly IServicioComprobante servicioComprobante;
        private readonly IServicioCargaArchivos cargaArchivos;
        private readonly IServicioReintegro servicioReintegro;
        private readonly IServicioCatalogos servicioCatalogos;

        public RegistroController(IServicioViaticos servicioViaticos, IServicioComprobante servicioComprobante,
            IServicioCargaArchivos servicioCargaArchivos, IServicioReintegro servicioReintegro, IServicioCatalogos servicioCatalogos)
        {
            this.servicioViaticos = servicioViaticos;
            this.servicioComprobante = servicioComprobante;
            this.servicioReintegro = servicioReintegro;
            cargaArchivos = servicioCargaArchivos;
            this.servicioCatalogos = servicioCatalogos;
        }

        public IActionResult Index()
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var model = new DTODatosViaticos
            {
                CatalogoDirecciones = servicioCatalogos.ObtenerDirecciones(),
                CatalogoCapitulo = servicioCatalogos.ObtenerCapitulos(),
            };

            ViewBag.Mensaje = Mensaje;

            return View(model);
        }

        public IActionResult Comprobacion(string? mensaje = null)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var catalogoOficio = servicioViaticos.ObtenerNoViaticos();
            var model = new DTODatosComprobante()
            {
                CatalogoOficio = catalogoOficio,
                CatalogoDirecciones = servicioCatalogos.ObtenerDirecciones()
            };

            ViewBag.Mensaje = mensaje;

            return View(model);
        }

        public IActionResult Reintegro()
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");


            var catalogoOficio = servicioViaticos.ObtenerNoViaticos();
            var model = new DTODatosReintegro()
            {
                CatalogoOficio = catalogoOficio
            };

            ViewBag.Mensaje = Mensaje;

            return View(model);
        }

        [HttpPost]
        public IActionResult RegistrarComprobacion(DTODatosComprobante model)
        {
            string oficio = $"{model.Clave}{model.NoOficio}/{DateTime.Now.Year}";
            string oficioArea = $"{model.ClaveArea}{model.NoOficioArea}/{DateTime.Now.Year}";
            string rutaArchivo = model.Archivo != null ?
                 cargaArchivos.CargarArchivo(model.Archivo.OpenReadStream(), model.Archivo.FileName, oficio) :
                 string.Empty;

            Comprobante comprobante = new(oficio, model.OficioSolicitud, (decimal)model.Monto,
                (DateTime)model.FechaOficio, rutaArchivo, model.Clc, oficioArea);

            servicioComprobante.Agregar(comprobante);

            string mensaje = "Comprobante registrado con éxito";

            return RedirectToAction("Comprobacion", new { mensaje });
        }

        [HttpPost]
        public IActionResult RegistrarReintegro(DTODatosReintegro model)
        {
            Guid id = Guid.NewGuid();
            string rutaArchivo = model.Archivo != null ?
                cargaArchivos.CargarArchivo(model.Archivo.OpenReadStream(), model.Archivo.FileName, id.ToString()) :
                string.Empty;

            Reintegro reintegro = new(id, model.OficioViaticos, (decimal)model.Monto, (DateTime)model.Fecha, model.Folio, rutaArchivo);

            servicioReintegro.Agregar(reintegro);

            Mensaje = "Reitegro registrado con éxito";

            return RedirectToAction("Reintegro");
        }

        [HttpPost]
        public IActionResult RegistrarViaticos(DTODatosViaticos model)
        {
            var catalogoDireccion = servicioCatalogos.ObtenerDirecciones();
            Guid direccion = catalogoDireccion.First(x => x.Clave == model.Clave).Id;
            string oficio = $"{model.Clave}{model.Oficio}/{DateTime.Now.Year}";
            string rutaArchivo = model.Archivo != null ?
                cargaArchivos.CargarArchivo(model.Archivo.OpenReadStream(), model.Archivo.FileName, oficio) :
                string.Empty;

            Viaticos viaticos = new(oficio, (decimal)model.Monto, model.Descripcion, (DateTime)model.FechaInicio,
                (DateTime)model.FechaInicio, model.Destino, rutaArchivo, (Guid)model.Capitulo, direccion);

            servicioViaticos.Agregar(viaticos);

            Mensaje = "Viaticos registrados con éxito";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                try
                {
                    string fileName = Path.GetFileName(file.FileName);
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    ViewBag.Message = "File uploaded successfully!";
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Error: " + ex.Message;
                }
            }
            else
            {
                ViewBag.Message = "No file uploaded.";
            }

            return PartialView("_UploadMessage");
        }
    }
}
