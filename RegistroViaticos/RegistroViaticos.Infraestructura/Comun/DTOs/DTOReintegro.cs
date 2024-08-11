namespace RegistroViaticos.Infraestructura.Comun.DTOs
{
    public class DTOReintegro
    {
        public Guid Id { get; set; }
        public string OficioViaticos { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string Folio { get; set; }
        public string RutaArchivo { get; set; }
    }
}
