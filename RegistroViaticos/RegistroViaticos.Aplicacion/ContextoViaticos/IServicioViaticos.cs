using RegistroViaticos.Dominio.ContextoViaticos;

namespace RegistroViaticos.Aplicacion.ContextoViaticos
{
    public interface IServicioViaticos : IServicioRegistro<Viaticos, string>
    {
        IEnumerable<string> ObtenerNoViaticos();
        IEnumerable<Confronta> ObtenerConfronta();
    }
}
