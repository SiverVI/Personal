using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoViaticos;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoViaticos
{
    public class RepositorioConfrontaSQL : IRepositorioConfronta
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioConfrontaSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public IEnumerable<Confronta> Obtener()
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerConfrontaViaticos]";

            List<Confronta> confronta = new();

            try
            {
                IEnumerable<DTOConfronta> lista = unidadDeTrabajo.Conexion.Query<DTOConfronta>(sp, parameters, commandType: CommandType.StoredProcedure);
                if (lista.Any())
                {
                    foreach (DTOConfronta dto in lista)
                    {
                        confronta.Add(Mapeo(dto));
                    }
                }
                return confronta;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Confronta Mapeo(DTOConfronta dto)
        {
            return new Confronta(dto.Direccion, dto.Oficio, dto.MontoSolicitado, dto.MontoComprobado, dto.MontoReintegrado,
                dto.MontoRecuperado, dto.MontoFaltante, dto.Estado);
        }
    }
}
