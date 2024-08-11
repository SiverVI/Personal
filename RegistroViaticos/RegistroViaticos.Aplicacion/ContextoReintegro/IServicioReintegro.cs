using RegistroViaticos.Dominio.ContextoReintegro;

namespace RegistroViaticos.Aplicacion.ContextoReintegro
{
    public interface IServicioReintegro : IServicioRegistro<Reintegro, Guid>
    {
        IEnumerable<Reintegro> ObtenerPorOficio(string oficio);
    }
}
