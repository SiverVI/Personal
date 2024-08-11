namespace RegistroViaticos.Dominio.ContextoViaticos
{
    public class Viaticos
    {
        public string Oficio { get; }
        public decimal Monto { get; }
        public string Descripcion { get; }
        public DateTime FechaInicio { get; }
        public DateTime FechaFin { get; }
        public string Destino { get; }
        public string RutaArchivo { get; }
        public Guid Capitulo { get; }
        public Guid Direccion { get; }

        public Viaticos(string oficio, decimal monto, string descripcion, DateTime fechaInicio, DateTime fechaFin, string destino, string rutaArchivo, Guid capitulo, Guid direccion)
        {
            Oficio = oficio;
            Monto = monto;
            Descripcion = descripcion;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            Destino = destino;
            RutaArchivo = rutaArchivo;
            Capitulo = capitulo;
            Direccion = direccion;
        }
    }
}
