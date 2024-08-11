namespace RegistroViaticos.Dominio.ContextoViaticos
{
    public class Confronta
    {
        public string Direccion { get; }
        public string Oficio { get; }
        public decimal MontoSolicitado { get; }
        public decimal MontoComprobado { get; }
        public decimal MontoReintegrado { get; }
        public decimal MontoRecuperado { get; }
        public decimal MontoFaltante { get; }
        public string Estado { get; }

        public Confronta(string direccion, string oficio, decimal montoSolicitado, decimal montoComprobado, decimal montoReintegrado, decimal montoRecuperado, decimal montoFaltante, string estado)
        {
            Direccion = direccion;
            Oficio = oficio;
            MontoSolicitado = montoSolicitado;
            MontoComprobado = montoComprobado;
            MontoReintegrado = montoReintegrado;
            MontoRecuperado = montoRecuperado;
            MontoFaltante = montoFaltante;
            Estado = estado;
        }
    }

}
