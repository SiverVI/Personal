using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoReintegro;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoReintegro
{
    public class RepositorioReintegroSQL : IRepositorioReintegro
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioReintegroSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public void Agregar(Reintegro obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[AgregarReintegro]";

            parameters.Add("@id", obj.Id, DbType.Guid);
            parameters.Add("@oficioViaticos", obj.OficioViaticos, DbType.String);
            parameters.Add("@monto", obj.Monto, DbType.Decimal);
            parameters.Add("@fecha", obj.Fecha, DbType.Date);
            parameters.Add("@folio", obj.Folio, DbType.String);
            parameters.Add("@rutaArchivo", obj.RutaArchivo, DbType.String);

            try
            {
                unidadDeTrabajo.Conexion.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Reintegro> Obtener(Dictionary<string, object>? parametros = null)
        {
            DynamicParameters parameters = new();
            string sp = "[dbo].[ObtenerReintegro]";

            if (parametros != null)
            {
                if (parametros.ContainsKey("id")) parameters.Add("@id", parametros["id"], DbType.Guid);
                if (parametros.ContainsKey("oficioViaticos")) parameters.Add("@oficioViaticos", parametros["oficioViaticos"], DbType.String);
            }

            List<Reintegro> reintegros = new();

            try
            {
                var lista = unidadDeTrabajo.Conexion.Query<DTOReintegro>(sp, parameters, commandType: CommandType.StoredProcedure);

                foreach (var item in lista)
                {
                    reintegros.Add(Mapeo(item));
                }

                return reintegros;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Reintegro Obtener(Guid id)
        {
            Dictionary<string, object> parametros = new()
            {
                { "id", id }
            };

            return Obtener(parametros).First();
        }

        public IEnumerable<Reintegro> ObtenerPorOficio(string oficioViaticos)
        {
            Dictionary<string, object> parametros = new()
            {
                { "oficioViaticos", oficioViaticos }
            };

            return Obtener(parametros);
        }

        private Reintegro Mapeo(DTOReintegro item)
        {
            return new Reintegro(item.Id, item.OficioViaticos, item.Monto, item.Fecha, item.Folio, item.RutaArchivo);
        }
    }
}
