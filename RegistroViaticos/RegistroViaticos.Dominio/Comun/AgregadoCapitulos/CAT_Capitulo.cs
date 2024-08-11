namespace RegistroViaticos.Dominio.Comun
{
    public class CAT_Capitulo
    {
        public Guid Capitulo { get; }
        public string Descripcion { get; }

        public CAT_Capitulo(Guid capitulo, string descripcion)
        {
            Capitulo = capitulo;
            Descripcion = descripcion;
        }
    }
}
