using System.ComponentModel.DataAnnotations;

namespace RegistroViaticos.Models
{
    public class DTODatosConfronta
    {
        [Display(Name = "Ofício")]
        public string Oficio { get; set; }

        [Display(Name = "Monto Solicitado")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal MontoSolicitado { get; set; }

        [Display(Name = "Monto Comprobado")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal MontoComprobado { get; set; }

        [Display(Name = "Monto Reintegrado")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal MontoReintegrado { get; set; }

        [Display(Name = "Monto Recuperado")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal MontoRecuperado { get; set; }

        [Display(Name = "Monto Faltante")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal MontoFaltante { get; set; }

        public string Estado { get; set; }
    }
}
