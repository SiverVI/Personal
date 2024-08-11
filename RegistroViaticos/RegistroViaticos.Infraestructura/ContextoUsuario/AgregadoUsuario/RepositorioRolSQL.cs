using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoUsuario;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoUsuario
{
    public class RepositorioRolSQL : IRepositorioRol
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioRolSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public Rol Obtener(Guid id)
        {
            Dictionary<string, object> param = new Dictionary<string, object>()
            {
                {"id",id }
            };

            return Obtener(param).First();
        }

        public IEnumerable<Rol> Obtener(Dictionary<string, object>? parametros = null)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerRol]";

            if (parametros != null)
            {
                if (parametros.ContainsKey("id")) parameters.Add("@id", parametros["id"], DbType.Guid);
            }

            List<Rol> roles = [];

            try
            {
                IEnumerable<DTORol> lista = unidadDeTrabajo.Conexion.Query<DTORol>(sp, parameters, commandType: CommandType.StoredProcedure);
                if (lista.Any())
                {
                    foreach (var dto in lista)
                    {
                        roles.Add(Mapeo(dto));
                    }
                }

                return roles;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private Rol Mapeo(DTORol dto)
        {
            return new Rol(dto.Id, dto.Rol);
        }
    }
}
