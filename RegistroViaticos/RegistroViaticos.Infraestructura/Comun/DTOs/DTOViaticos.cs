namespace RegistroViaticos.Infraestructura.Comun.DTOs
{
    public class DTOViaticos
    {
        public string Oficio { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Destino { get; set; }
        public string RutaArchivo {  get; set; }
        public Guid IdCapitulo { get; set; }
        public Guid IdDireccion { get; set; }
    }
}
