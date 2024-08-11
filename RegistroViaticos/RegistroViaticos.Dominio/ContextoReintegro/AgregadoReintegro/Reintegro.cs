namespace RegistroViaticos.Dominio.ContextoReintegro
{
    public class Reintegro
    {
        public Guid Id { get; }
        public string OficioViaticos { get; }
        public decimal Monto {  get; }
        public DateTime Fecha { get; }
        public string Folio {  get; }
        public string RutaArchivo {  get; }

        public Reintegro(Guid id, string oficioViaticos, decimal monto, DateTime fecha, string folio, string rutaArchivo)
        {
            Id = id;
            OficioViaticos = oficioViaticos;
            Monto = monto;
            Fecha = fecha;
            Folio = folio;
            RutaArchivo = rutaArchivo;
        }
    }
}
