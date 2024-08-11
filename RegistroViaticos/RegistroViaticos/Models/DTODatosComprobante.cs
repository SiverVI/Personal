using RegistroViaticos.Dominio.Comun;
using System.ComponentModel.DataAnnotations;

namespace RegistroViaticos.Models
{
    public class DTODatosComprobante
    {
        [Required, Display(Name = "Dirección o Subdirección")]
        public string? Clave { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Número de Oficio")]
        public int? NoOficio { get; set; }
        [Required, Display(Name = "Dirección o Subdirección")]
        public string? ClaveArea { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Número de Oficio del Área")]
        public int? NoOficioArea { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Solicitud de Viaticos")]
        public string? OficioSolicitud { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio")]
        public decimal? Monto { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Fecha del Oficio")]
        public DateTime? FechaOficio { get; set; }
        [Required, Display(Name = "CLC")]
        public string? Clc { get; set; }
        [Display(Name = "Archivo Adjunto")]
        public IFormFile? Archivo { get; set; }
        public IEnumerable<string>? CatalogoOficio { set; get; }
        public IEnumerable<CAT_Direccion>? CatalogoDirecciones { set; get; }
    }
}
