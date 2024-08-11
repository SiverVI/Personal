using RegistroViaticos.Dominio.ContextoComprobante;

namespace RegistroViaticos.Aplicacion.ContextoComprobante
{
    public interface IServicioComprobante : IServicioRegistro<Comprobante, string>
    {
        IEnumerable<Comprobante> ObtenerPorOficio(string oficio);
        CLC? ObtenerCLC(string id);
        IEnumerable<Comprobante> ObtenerPorCLC(string clc);
    }
}
