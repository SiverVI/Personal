using RegistroViaticos.Dominio.Comun;

namespace RegistroViaticos.Aplicacion.Comun
{
    public interface IServicioCatalogos
    {
        IEnumerable<CAT_Direccion> ObtenerDirecciones();
        IEnumerable<CAT_Capitulo> ObtenerCapitulos();
    }
}
