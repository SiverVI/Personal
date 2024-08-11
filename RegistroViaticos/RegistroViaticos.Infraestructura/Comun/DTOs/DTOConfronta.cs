namespace RegistroViaticos.Infraestructura.Comun.DTOs
{
    public class DTOConfronta
    {
        public string Direccion {  get; set; }
        public string Oficio { get; set; }
        public decimal MontoSolicitado { get; set; }
        public decimal MontoComprobado { get; set; }
        public decimal MontoReintegrado { get; set; }
        public decimal MontoRecuperado { get; set; }
        public decimal MontoFaltante { get; set; }
        public string Estado { get; set; }
    }
}
