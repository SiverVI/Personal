namespace RegistroViaticos.Dominio.ContextoReintegro
{
    public interface IRepositorioReintegro :IRepositorio<Reintegro,Guid>
    {
        IEnumerable<Reintegro> ObtenerPorOficio(string oficioViaticos);
    }
}
