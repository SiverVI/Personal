using RegistroViaticos.Dominio.ContextoViaticos;

namespace RegistroViaticos.Aplicacion.Comun
{
    public interface IServicioDescargas
    {
        Stream DescargarArchivo(string rutaArchivo);
        Stream DescargarConfronta(IEnumerable<Confronta> confronta);
    }
}
