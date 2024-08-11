namespace RegistroViaticos.Aplicacion
{
    public interface IServicioRegistro<T,I>
    {
        bool Agregar(T obj);
        IEnumerable<T> Obtener();
        T Obtener(I id);
    }
}
