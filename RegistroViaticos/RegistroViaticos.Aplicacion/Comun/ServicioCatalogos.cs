using RegistroViaticos.Dominio.Comun;

namespace RegistroViaticos.Aplicacion.Comun
{
    public class ServicioCatalogos : IServicioCatalogos
    {
        private readonly IRepositorioCAT_Direccion repositorioCAT_Direccion;
        private readonly IRepositorioCAT_Capitulo repositorioCAT_Capitulo;

        public ServicioCatalogos(IRepositorioCAT_Direccion repositorioCAT_Direccion, IRepositorioCAT_Capitulo repositorioCAT_Capitulo)
        {
            this.repositorioCAT_Direccion = repositorioCAT_Direccion;
            this.repositorioCAT_Capitulo = repositorioCAT_Capitulo;
        }

        public IEnumerable<CAT_Capitulo> ObtenerCapitulos()
        {
            return repositorioCAT_Capitulo.Obtener();
        }

        public IEnumerable<CAT_Direccion> ObtenerDirecciones()
        {
            return repositorioCAT_Direccion.Obtener();
        }
    }
}
