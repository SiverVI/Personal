using RegistroViaticos.Dominio.Comun;
using System.ComponentModel.DataAnnotations;

namespace RegistroViaticos.Models
{
    public class DTODatosViaticos
    {
        [Required, Display(Name = "Dirección o Subdirección")]
        public string? Clave { get; set; }
        [Required(ErrorMessage = "Campo obligatorio"), Display(Name = "Número de Oficio")]
        public int? Oficio { get; set; }
        [Required(ErrorMessage = "Campo obligatorio")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal? Monto { get; set; }
        [Required(ErrorMessage = "Campo obligatorio")]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "Campo obligatorio"), Display(Name = "Fecha del Oficio")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaInicio { get; set; }
        [Required(ErrorMessage = "Campo obligatorio"), Display(Name = "Fecha de Recepción")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? FechaRecepcion { get; set; }
        [Required]
        public string? Destino { get; set; }
        [Required]
        public Guid? Capitulo { get; set; }
        public IEnumerable<CAT_Direccion>? CatalogoDirecciones { get; set; }
        public IEnumerable<CAT_Capitulo>? CatalogoCapitulo { get; set; }
        public IFormFile? Archivo { get; set; }
        [Display(Name = "Oficio")]
        public string OficioCompleto { get; set; }
        [Display(Name = "Archivo Adjunto")]
        public string NombreArchivo { get; set; }
        [Display(Name = "Capítulo")]
        public string NombreCapitulo { get; set; }
    }
}
