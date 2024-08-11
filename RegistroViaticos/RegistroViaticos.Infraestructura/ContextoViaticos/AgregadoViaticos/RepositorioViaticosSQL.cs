using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoViaticos;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoViaticos
{
    public class RepositorioViaticosSQL : IRepositorioViaticos
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioViaticosSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public void Agregar(Viaticos obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[AgregarViacticos]";
            parameters.Add("@oficio", obj.Oficio, DbType.String);
            parameters.Add("@monto", obj.Monto, DbType.Currency);
            parameters.Add("@descripcion", obj.Descripcion, DbType.String);
            parameters.Add("@fechaInicio", obj.FechaInicio, DbType.Date);
            parameters.Add("@fechaFin", obj.FechaFin, DbType.Date);
            parameters.Add("@destino", obj.Destino, DbType.String);
            parameters.Add("@rutaArchivo", obj.RutaArchivo, DbType.String);
            parameters.Add("@capitulo", obj.Capitulo, DbType.Guid);
            parameters.Add("@direccion", obj.Direccion, DbType.Guid);

            try
            {
                unidadDeTrabajo.Conexion.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Viaticos> Obtener(Dictionary<string, object>? parametros = null)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerViaticos]";

            if (parametros != null)
            {
                if (parametros.ContainsKey("oficio")) parameters.Add("@oficio", parametros["oficio"], DbType.String);
            }
            List<Viaticos> viaticos = new();
            try
            {
                IEnumerable<DTOViaticos> lista = unidadDeTrabajo.Conexion.Query<DTOViaticos>(sp, parameters, commandType: CommandType.StoredProcedure);
                if (lista.Any())
                {
                    foreach (DTOViaticos dto in lista)
                    {
                        viaticos.Add(MapeoViaticos(dto));
                    }
                }
                return viaticos;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Viaticos Obtener(string id)
        {
            Dictionary<string, object> parametros = new()
            {
                { "oficio", id }
            };

            return Obtener(parametros).First();
        }

        private Viaticos MapeoViaticos(DTOViaticos dto)
        {
            return new Viaticos(dto.Oficio, dto.Monto, dto.Descripcion, dto.FechaInicio, dto.FechaFin, dto.Destino, dto.RutaArchivo, dto.IdCapitulo, dto.IdDireccion);
        }
    }

}
