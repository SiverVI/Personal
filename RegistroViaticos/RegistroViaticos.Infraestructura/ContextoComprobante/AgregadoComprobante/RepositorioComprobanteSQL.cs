using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoComprobante;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoComprobante
{
    public class RepositorioComprobanteSQL : IRepositorioComprobante
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioComprobanteSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public void Agregar(Comprobante obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[AgregarComprobante]";
            parameters.Add("@oficio", obj.Oficio, DbType.String);
            parameters.Add("@oficioViaticos", obj.OficioViaticos, DbType.String);
            parameters.Add("@monto", obj.Monto, DbType.Decimal);
            parameters.Add("@fecha", obj.Fecha, DbType.Date);
            parameters.Add("@rutaArchivo", obj.RutaArchivo, DbType.String);
            parameters.Add("@clc", obj.CLC, DbType.String);
            parameters.Add("@oficioArea", obj.OficioArea, DbType.String);

            try
            {
                unidadDeTrabajo.Conexion.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Comprobante Obtener(string id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>()
            {
                {"oficio", id}
            };

            return Obtener(parameters).First();
        }

        public IEnumerable<Comprobante> Obtener(Dictionary<string, object>? parametros = null)
        {
            DynamicParameters parameters = new();
            string sp = "[dbo].[ObtenerComprobante]";

            if (parametros != null)
            {
                if (parametros.ContainsKey("oficio")) parameters.Add("@oficio", parametros["oficio"], DbType.String);
                if (parametros.ContainsKey("oficioViaticos")) parameters.Add("@oficioViaticos", parametros["oficioViaticos"], DbType.String);
            }

            List<Comprobante> comprobantes = new List<Comprobante>();

            try
            {
                var lista = unidadDeTrabajo.Conexion.Query<DTOComprobante>(sp, parameters, commandType: CommandType.StoredProcedure);

                foreach (var dto in lista)
                {
                    comprobantes.Add(Mapeo(dto));
                }

                return comprobantes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Comprobante> ObtenerPorOficio(string oficioViaticos)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>()
            {
                {"oficioViaticos", oficioViaticos}
            };

            return Obtener(parameters);
        }

        private Comprobante Mapeo(DTOComprobante dto)
        {
            return new Comprobante(dto.Oficio, dto.OficioViaticos, dto.Monto, dto.Fecha, dto.RutaArchivo, dto.CLC, dto.OficioArea);
        }
    }
}
