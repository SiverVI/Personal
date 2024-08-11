namespace RegistroViaticos.Dominio.Comun
{
    public class CAT_Direccion
    {
        public Guid Id { get; }
        public string Clave { get; }
        public string Descripcion { get; }
        public CAT_Direccion(Guid id, string clave, string descripcion)
        {
            Id = id;
            Clave = clave;
            Descripcion = descripcion;
        }
    }
}
