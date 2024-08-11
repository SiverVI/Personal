using System.ComponentModel.DataAnnotations;

namespace RegistroViaticos.Models
{
    public class DTODatosRecuperado
    {
        [Display(Name = "Oficio/Folio")]
        public string Identificador {  get; set; }
        [Display(Name = "Tipo")]
        public string Tipo { get; set; }
        [DisplayFormat(DataFormatString = "{0:C}")] 
        public string Monto { get; set; }
        public string Fecha { get; set; }
        public string CLC { get; set; }
        public string Estado { get; set; }
        public string NombreArchivo { get; set; }
        public string FechaPagada {  get; set; }
        public string ReferenciaPago {  get; set; }
        public string DiasNaturales {  get; set; }
    }
}
