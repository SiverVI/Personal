using System.ComponentModel.DataAnnotations;

namespace RegistroViaticos.Models
{
    public class DTODatosReintegro
    {
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Solicitud de Viaticos")]
        public string? OficioViaticos { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio")] 
        public decimal? Monto { get; set; }
        [Required(ErrorMessage = "Campo Obligatorio"), Display(Name = "Fecha")] 
        public DateTime? Fecha { get; set; }
        [Required]
        public string? Folio { get; set; }
        [Display(Name = "Archivo Adjunto")]
        public IFormFile? Archivo { get; set; }
        public IEnumerable<string>? CatalogoOficio { set; get; }

    }
}
