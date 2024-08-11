using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoComprobante;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoComprobante.AgregadoCLC
{
    public class RepositorioCLCSQL : IRepositorioCLC
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioCLCSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public CLC? Obtener(long id)
        {
            DynamicParameters parameters = new();
            string sp = "[dbo].[ObtenerCLC]";

            parameters.Add("@clc", id, DbType.Int64);

            try
            {
                var elemento = unidadDeTrabajo.Conexion.Query<DTOCLC>(sp, parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();

                return Mapeo(elemento);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private CLC Mapeo(DTOCLC elemento)
        {
            return new CLC(elemento.CLC, elemento.Importe_neto, elemento.Estatus_actual, DateOnly.FromDateTime(elemento.Fecha_Pagada), elemento.Ref_Pago, elemento.Dias_naturales);
        }
    }
}
