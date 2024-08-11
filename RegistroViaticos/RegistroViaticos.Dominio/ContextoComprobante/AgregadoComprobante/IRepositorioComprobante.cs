namespace RegistroViaticos.Dominio.ContextoComprobante
{
    public interface IRepositorioComprobante : IRepositorio<Comprobante,string>
    {
        IEnumerable<Comprobante> ObtenerPorOficio(string oficioViaticos);
    }
}
