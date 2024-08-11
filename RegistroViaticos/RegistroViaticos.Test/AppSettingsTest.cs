using RegistroViaticos.Dominio.Comun;

namespace RegistroViaticos.Test
{
    public class AppSettingsTest : IAppSettings
    {
        public string CadenaDeConexion()
        {
            return "Server=(localdb)\\MSSQLLocalDB; Database=Viaticos; User Id=Aplicacion; Password=Aplicacion; Connection Timeout=120; Persist Security Info=True";
        }

        public string RutadeArchivosCargados()
        {
            return "C:\\ArchivosCargados";
        }
    }
}
