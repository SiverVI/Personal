using System.Data;

namespace RegistroViaticos.Dominio.Comun
{
    public interface IUnidadDeTrabajo : IDisposable
    {
        Guid Id { get; }
        IDbConnection Conexion { get; }
        IDbTransaction Transaccion { get; }
        void Comenzar();
        void Completar();
        void Retroceder();
    }
}
