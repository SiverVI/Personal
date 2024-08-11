using Microsoft.AspNetCore.Mvc;
using RegistroViaticos.Aplicacion.ContextoComprobante;
using RegistroViaticos.Aplicacion.ContextoReintegro;
using RegistroViaticos.Aplicacion.ContextoViaticos;
using RegistroViaticos.Models;

namespace RegistroViaticos.Controllers
{
    public class Confronta2Controller : Controller
    {
        private readonly IServicioViaticos servicioViaticos;
        private readonly IServicioComprobante servicioComprobante;
        private readonly IServicioReintegro servicioReintegro;

        public Confronta2Controller(IServicioViaticos servicioViaticos, IServicioComprobante servicioComprobante, IServicioReintegro servicioReintegro)
        {
            this.servicioViaticos = servicioViaticos;
            this.servicioComprobante = servicioComprobante;
            this.servicioReintegro = servicioReintegro;
        }

        public IActionResult Index()
        {
            var datosConfronta = servicioViaticos.ObtenerConfronta();
            
            List<DTODatosConfronta> model = new List<DTODatosConfronta>();

            foreach (var item in datosConfronta)
            {
                model.Add(new DTODatosConfronta()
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
            return View(model);
        }

        public IActionResult ObtenerDetalles(string oficio)
        {
            var comprobantes = servicioComprobante.ObtenerPorOficio(oficio);
            var reintegros = servicioReintegro.ObtenerPorOficio(oficio);

            List<DTODatosRecuperado> model = new List<DTODatosRecuperado>();

            foreach (var item in comprobantes)
            {
                model.Add(new DTODatosRecuperado()
                {
                    Fecha = item.Fecha.ToShortDateString(),
                    Identificador = item.Oficio,
                    Monto = item.Monto.ToString("C2"),
                    Tipo = "Comprobante"
                });
            }

            foreach (var item in reintegros)
            {
                model.Add(new DTODatosRecuperado()
                {
                    Fecha = item.Fecha.ToShortDateString(),
                    Identificador = item.Folio,
                    Monto = item.Monto.ToString("C2"),
                    Tipo = "Reintegro"
                });
            }

            return Json(model);
        }
    }
}
