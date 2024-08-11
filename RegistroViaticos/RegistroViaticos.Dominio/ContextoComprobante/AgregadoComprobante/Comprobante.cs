namespace RegistroViaticos.Dominio.ContextoComprobante
{
    public class Comprobante
    {
        public string Oficio { get; }
        public string OficioArea { get; }
        public string OficioViaticos { get; }
        public decimal Monto {  get; }
        public DateTime Fecha { get; }
        public string RutaArchivo {  get; }
        public string CLC {  get; }

        public Comprobante(string oficio, string oficioViaticos, decimal monto, DateTime fecha, string rutaArchivo, string cLC, string oficioArea)
        {
            Oficio = oficio;
            OficioViaticos = oficioViaticos;
            Monto = monto;
            Fecha = fecha;
            RutaArchivo = rutaArchivo;
            CLC = cLC;
            OficioArea = oficioArea;
        }
    }
}
