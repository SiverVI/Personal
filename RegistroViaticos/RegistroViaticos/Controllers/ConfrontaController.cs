using Abp.MimeTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using RegistroViaticos.Aplicacion.Comun;
using RegistroViaticos.Aplicacion.ContextoComprobante;
using RegistroViaticos.Aplicacion.ContextoReintegro;
using RegistroViaticos.Aplicacion.ContextoViaticos;
using RegistroViaticos.Models;
using X.PagedList;

namespace RegistroViaticos.Controllers
{
    public class ConfrontaController : SesionController
    {
        private readonly IServicioViaticos servicioViaticos;
        private readonly IServicioComprobante servicioComprobante;
        private readonly IServicioReintegro servicioReintegro;
        private readonly IServicioDescargas servicioDescargas;
        private readonly IServicioCatalogos servicioCatalogos;

        public ConfrontaController(IServicioViaticos servicioViaticos, IServicioComprobante servicioComprobante, IServicioReintegro servicioReintegro, IServicioDescargas servicioDescargas, IServicioCatalogos servicioCatalogos)
        {
            this.servicioViaticos = servicioViaticos;
            this.servicioComprobante = servicioComprobante;
            this.servicioReintegro = servicioReintegro;
            this.servicioDescargas = servicioDescargas;
            this.servicioCatalogos = servicioCatalogos;
        }
        public IActionResult Index()
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var confronta = servicioViaticos.ObtenerConfronta();
            List<DTODatosConfronta> datos = [];

            foreach (var item in confronta)
            {
                datos.Add(new DTODatosConfronta()
                {
                    Estado = item.Estado,
                    MontoComprobado = item.MontoComprobado,
                    MontoFaltante = item.MontoFaltante,
                    MontoRecuperado = item.MontoRecuperado,
                    MontoReintegrado = item.MontoReintegrado,
                    MontoSolicitado = item.MontoSolicitado,
                    Oficio = item.Oficio
                });
            }

            int pageSize = 13;
            ViewBag.Page = 1;
            return View(datos.ToPagedList(1, pageSize));
        }

        public IActionResult BuscarCLC(string clc)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var comprobantes = servicioComprobante.ObtenerPorCLC(clc);
            var confronta = servicioViaticos.ObtenerConfronta();

            List<DTODatosConfronta> datos = [];

            foreach (var item in confronta.Where(x => comprobantes.Select(y => y.OficioViaticos).Contains(x.Oficio)))
            {
                datos.Add(new DTODatosConfronta()
                {
                    Estado = item.Estado,
                    MontoComprobado = item.MontoComprobado,
                    MontoFaltante = item.MontoFaltante,
                    MontoRecuperado = item.MontoRecuperado,
                    MontoReintegrado = item.MontoReintegrado,
                    MontoSolicitado = item.MontoSolicitado,
                    Oficio = item.Oficio
                });
            }

            int pageSize = 13;
            ViewBag.Page = 1;
            return View("Index", datos.ToPagedList(1, pageSize));

        }

        public IActionResult DatosTabla(string oficio, string montoSolicitadoOp, decimal? montoSolicitado,
                           string montoComprobadoOp, decimal? montoComprobado,
                           string montoReintegradoOp, decimal? montoReintegrado,
                           string montoRecuperadoOp, decimal? montoRecuperado,
                           string montoFaltanteOp, decimal? montoFaltante,
                           string estado, string page)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");
            
            var confronta = servicioViaticos.ObtenerConfronta();
            List<DTODatosConfronta> datos = [];

            foreach (var item in confronta)
            {
                datos.Add(new DTODatosConfronta()
                {
                    Estado = item.Estado,
                    MontoComprobado = item.MontoComprobado,
                    MontoFaltante = item.MontoFaltante,
                    MontoRecuperado = item.MontoRecuperado,
                    MontoReintegrado = item.MontoReintegrado,
                    MontoSolicitado = item.MontoSolicitado,
                    Oficio = item.Oficio
                });
            }

            if (!string.IsNullOrEmpty(oficio))
            {
                datos = datos.Where(d => d.Oficio.Contains(oficio)).ToList();
            }

            if (montoSolicitado != null)
            {
                switch (montoSolicitadoOp)
                {
                    case "eq":
                        datos = datos.Where(d => d.MontoSolicitado == montoSolicitado).ToList();
                        break;
                    case "lt":
                        datos = datos.Where(d => d.MontoSolicitado < montoSolicitado).ToList();
                        break;
                    case "gt":
                        datos = datos.Where(d => d.MontoSolicitado > montoSolicitado).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (montoComprobado != null)
            {
                switch (montoComprobadoOp)
                {
                    case "eq":
                        datos = datos.Where(d => d.MontoComprobado == montoComprobado).ToList();
                        break;
                    case "lt":
                        datos = datos.Where(d => d.MontoComprobado < montoComprobado).ToList();
                        break;
                    case "gt":
                        datos = datos.Where(d => d.MontoComprobado > montoComprobado).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (montoReintegrado != null)
            {
                switch (montoReintegradoOp)
                {
                    case "eq":
                        datos = datos.Where(d => d.MontoReintegrado == montoReintegrado).ToList();
                        break;
                    case "lt":
                        datos = datos.Where(d => d.MontoReintegrado < montoReintegrado).ToList();
                        break;
                    case "gt":
                        datos = datos.Where(d => d.MontoReintegrado > montoReintegrado).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (montoRecuperado != null)
            {
                switch (montoRecuperadoOp)
                {
                    case "eq":
                        datos = datos.Where(d => d.MontoRecuperado == montoRecuperado).ToList();
                        break;
                    case "lt":
                        datos = datos.Where(d => d.MontoRecuperado < montoRecuperado).ToList();
                        break;
                    case "gt":
                        datos = datos.Where(d => d.MontoRecuperado > montoRecuperado).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (montoFaltante != null)
            {
                switch (montoFaltanteOp)
                {
                    case "eq":
                        datos = datos.Where(d => d.MontoFaltante == montoFaltante).ToList();
                        break;
                    case "lt":
                        datos = datos.Where(d => d.MontoFaltante < montoFaltante).ToList();
                        break;
                    case "gt":
                        datos = datos.Where(d => d.MontoFaltante > montoFaltante).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (!string.IsNullOrEmpty(estado))
            {
                datos = datos.Where(d => d.Oficio.StartsWith(estado)).ToList();
            }

            if (!int.TryParse(page, out int result))
            {

            }

            ViewBag.OficioFilter = oficio;
            ViewBag.MontoSolicitadoFilterOp = montoSolicitadoOp;
            ViewBag.MontoSolicitadoFilter = montoSolicitado;
            ViewBag.MontoComprobadoFilterOp = montoComprobadoOp;
            ViewBag.MontoComprobadoFilter = montoComprobado;
            ViewBag.MontoReintegradoFilterOp = montoReintegradoOp;
            ViewBag.MontoReintegradoFilter = montoReintegrado;
            ViewBag.MontoRecuperadoFilterOp = montoRecuperadoOp;
            ViewBag.MontoRecuperadoFilter = montoRecuperado;
            ViewBag.MontoFaltanteFilterOp = montoFaltanteOp;
            ViewBag.MontoFaltanteFilter = montoFaltante;
            ViewBag.EstadoFilter = estado;
            ViewBag.Page = result;

            int pageSize = 13;
            int pageNumber = result;

            return PartialView("_TablaDatosParcial", datos.ToPagedList(pageNumber, pageSize));
        }

        public IActionResult ObtenerComprobantes(string oficio)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var comprobantes = servicioComprobante.ObtenerPorOficio(oficio);
            throw new NotImplementedException();
        }

        public IActionResult ObtenerDetalles(string oficio)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");

            var comprobantes = servicioComprobante.ObtenerPorOficio(oficio);
            var reintegros = servicioReintegro.ObtenerPorOficio(oficio);

            List<DTODatosRecuperado> model = [];

            foreach (var item in comprobantes)
            {
                var clc = servicioComprobante.ObtenerCLC(item.CLC);

                string montoReal = clc == null || clc.Estatus == "CANCEMOV" ? item.Monto.ToString("C2") : clc.Importe.ToString("C2");

                model.Add(new DTODatosRecuperado()
                {
                    Fecha = item.Fecha.ToShortDateString(),
                    Identificador = item.Oficio,
                    Monto = montoReal,
                    Tipo = "Comprobante",
                    CLC = item.CLC,
                    Estado = clc != null ? clc.Estatus : "Sin Datos",
                    NombreArchivo = string.IsNullOrEmpty(item.RutaArchivo) ? string.Empty : $"Oficio={item.Oficio}&Tipo=comprobante",
                    FechaPagada = clc != null ? clc.FechaPagada.ToShortDateString() : "N/A",
                    DiasNaturales = clc != null ? clc.Dias.ToString() : "N/A",
                    ReferenciaPago = clc != null ? clc.Referencia.ToString() : "N/A"
                });
            }

            foreach (var item in reintegros)
            {
                model.Add(new DTODatosRecuperado()
                {
                    Fecha = item.Fecha.ToShortDateString(),
                    Identificador = item.Folio,
                    Monto = item.Monto.ToString("C2"),
                    Tipo = "Reintegro",
                    CLC = "N/A",
                    Estado = "N/A",
                    NombreArchivo = string.IsNullOrEmpty(item.RutaArchivo) ? string.Empty : $"Oficio={item.Id}&Tipo=reintegro",
                    FechaPagada = "N/A",
                    DiasNaturales = "N/A",
                    ReferenciaPago = "N/A"
                });
            }

            return Json(model);
        }

        public IActionResult DescargarExcel(string fileName)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");
            
            fileName = $"{fileName}{DateTime.Now:yyyyMMdd}.xlsx";
            var lista = servicioViaticos.ObtenerConfronta();
            var stream = (MemoryStream)servicioDescargas.DescargarConfronta(lista);

            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName + ".xlsx");
        }

        public IActionResult DescargarArchivo(string oficio, string tipo)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");
            
            string ruta = string.Empty;
            switch (tipo)
            {
                case "viatico":
                    ruta = servicioViaticos.Obtener(oficio).RutaArchivo;
                    break;
                case "comprobante":
                    ruta = servicioComprobante.Obtener(oficio).RutaArchivo;
                    break;
                case "reintegro":
                    Guid id = new(oficio);
                    ruta = servicioReintegro.Obtener(id).RutaArchivo;
                    break;
                default:
                    break;
            }

            var stream = (MemoryStream)servicioDescargas.DescargarArchivo(ruta);
            // Obtener el tipo MIME basado en la extensión del archivo
            MimeTypeMap mimeTypeMap = new();
            string contentType = mimeTypeMap.GetMimeType(Path.GetExtension(ruta));

            return File(stream.ToArray(), contentType, Path.GetFileName(ruta));
        }

        public IActionResult Viaticos(string oficio)
        {
            if (Usuario == null)
                return RedirectToAction("Login", "InicioSesion");
            
            var viaticos = servicioViaticos.Obtener(oficio);

            var catalogoCapitulo = servicioCatalogos.ObtenerCapitulos();
            string capitulo = catalogoCapitulo.First(x => x.Capitulo == viaticos.Capitulo).Descripcion;

            DTODatosViaticos model = new()
            {
                OficioCompleto = viaticos.Oficio,
                Monto = viaticos.Monto,
                Descripcion = viaticos.Descripcion,
                FechaInicio = viaticos.FechaInicio,
                FechaRecepcion = viaticos.FechaFin,
                Destino = viaticos.Destino,
                NombreCapitulo = capitulo,
                NombreArchivo = Path.GetFileName(viaticos.RutaArchivo)
            };

            return View(model);
        }
    }
}
