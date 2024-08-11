namespace RegistroViaticos.Infraestructura.Comun.DTOs
{
    public class DTOComprobante
    {
        public string Oficio {  get; set; }
        public string OficioViaticos {  get; set; }
        public decimal Monto {  get; set; }
        public DateTime Fecha { get; set; }
        public string RutaArchivo {  get; set; }
        public string CLC {  get; set; }
        public string OficioArea {  get; set; }
    }
}
