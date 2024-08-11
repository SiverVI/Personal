namespace RegistroViaticos.Infraestructura.Comun.DTOs
{
    public class DTOCLC
    {
        public long CLC { get; set; }
        public decimal Importe_neto { get; set; }
        public string Estatus_actual { get; set; }
        public DateTime Fecha_Pagada { get; set; }
        public int Ref_Pago { get; set; }
        public short Dias_naturales { get; set; }

    }
}
