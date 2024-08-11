using RegistroViaticos.Dominio.Comun;
using System.Data;
using System.Data.SqlClient;

namespace RegistroViaticos.Infraestructura.Comun
{
    public class FabricaConexionBaseDatos : IFabricaConexionBaseDatos
    {
        private readonly string _conexion;

        public FabricaConexionBaseDatos(IAppSettings appSettings)
        {
            _conexion = appSettings.CadenaDeConexion();
        }
        public IDbConnection Crear()
        {
            return new SqlConnection(_conexion);
        }
    }
}
