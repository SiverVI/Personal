namespace RegistroViaticos.Dominio
{
    public interface IRepositorio<T,I>
    {
        void Agregar (T obj);
        IEnumerable<T> Obtener(Dictionary<string, object>? parametros = null);
        T Obtener(I id);
    }
}
