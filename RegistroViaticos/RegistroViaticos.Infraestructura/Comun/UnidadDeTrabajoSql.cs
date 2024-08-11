using RegistroViaticos.Dominio.Comun;
using System.Data;

namespace RegistroViaticos.Infraestructura.Comun
{
    public class UnidadDeTrabajoSql : IUnidadDeTrabajo
    {
        public UnidadDeTrabajoSql(IFabricaConexionBaseDatos fabricaConexionBaseDatos)
        {
            Id = Guid.NewGuid();
            Conexion = fabricaConexionBaseDatos.Crear();
            Conexion.Open();
            Transaccion = null!;
        }
        public Guid Id { get; set; }

        public IDbConnection Conexion { get; set; }

        public IDbTransaction Transaccion { get; set; }

        public void Comenzar() => Transaccion = Conexion.BeginTransaction();

        public void Completar() => Transaccion.Commit();

        public void Dispose() 
        {
            Conexion.Close();
            Conexion.Dispose();
            Transaccion?.Dispose();
            Transaccion = null!;
        }

        public void Retroceder() => Transaccion.Rollback();
    }
}
