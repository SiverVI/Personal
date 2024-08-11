using Microsoft.Extensions.Configuration;
using RegistroViaticos.Dominio.Comun;

namespace RegistroViaticos.Infraestructura.Comun
{
    public class AppSettings : IAppSettings
    {
        private IConfiguration configuration;

        public AppSettings(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string CadenaDeConexion()
        {
            return configuration.GetSection("ConnectionStrings:Viaticos").Value!;
        }

        public string RutadeArchivosCargados()
        {
            return configuration.GetSection("Configuracion:RutaCarga").Value!;
        }
    }
}
