using System.Data;

namespace RegistroViaticos.Dominio.Comun
{
    public interface IFabricaConexionBaseDatos
    {
        public IDbConnection Crear();
    }
}
