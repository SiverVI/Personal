namespace RegistroViaticos.Dominio.ContextoComprobante
{
    public class CLC
    {
        public long Id { get; }
        public decimal Importe { get; }
        public string Estatus {  get; }
        public DateOnly FechaPagada { get; }
        public int Referencia {  get; }
        public short Dias {  get; }

        public CLC(long id, decimal importe, string estatus, DateOnly fechaPagada, int referencia, short dias)
        {
            Id = id;
            Importe = importe;
            Estatus = estatus;
            FechaPagada = fechaPagada;
            Referencia = referencia;
            Dias = dias;
        }
    }
}
