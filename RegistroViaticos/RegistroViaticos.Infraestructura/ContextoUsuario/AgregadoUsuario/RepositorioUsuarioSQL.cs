using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoUsuario;
using System.Data;

namespace RegistroViaticos.Infraestructura.ContextoUsuario
{
    public class RepositorioUsuarioSQL : IRepositorioUsuario
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;
        private readonly IRepositorioRol repositorioRol;

        public RepositorioUsuarioSQL(IUnidadDeTrabajo unidadDeTrabajo, IRepositorioRol repositorioRol)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
            this.repositorioRol = repositorioRol;
        }

        public void ActualizarContrasena(Guid id, string contrasena)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ActualizarContrasena]";

            parameters.Add("@id", id, DbType.Guid);
            parameters.Add("@contrasena",contrasena, DbType.String);

            try
            {
                unidadDeTrabajo.Conexion.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Agregar(Usuario obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[AgregarUsuario]";

            parameters.Add("@id", obj.Id, DbType.Guid);
            parameters.Add("@nombre", obj.Nombre, DbType.String);
            parameters.Add("@contrasena", obj.Contrasena, DbType.String);
            parameters.Add("@idRol", obj.Rol.Id, DbType.Guid);
            parameters.Add("@correo", obj.CorreoElectronico.Valor);

            try
            {
                unidadDeTrabajo.Conexion.Execute(sp, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Usuario> Obtener(Dictionary<string, object>? parametros = null)
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerUsuario]";

            if (parametros != null)
            {
                if (parametros.ContainsKey("id")) parameters.Add("@id", parametros["id"], DbType.Guid);
                if (parametros.ContainsKey("correo")) parameters.Add("@correo", parametros["correo"], DbType.String);
                if (parametros.ContainsKey("nombre")) parameters.Add("@nombre", parametros["nombre"], DbType.String);
            }

            List<Usuario> usuarios = [];

            try
            {
                IEnumerable<DTOUsuario> dtos = unidadDeTrabajo.Conexion.Query<DTOUsuario>(sp, parameters, commandType: CommandType.StoredProcedure);

                foreach (var dto in dtos)
                {
                    usuarios.Add(Mapeo(dto));
                }

                return usuarios;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Usuario Obtener(Guid id)
        {
            Dictionary<string, object> param = new Dictionary<string, object>()
            {
                { "id", id }
            };

            return Obtener(param).First();
        }

        public Usuario? Obtener(CorreoElectronico correoElectronico)
        {
            Dictionary<string, object> param = new Dictionary<string, object>()
            {
                {"correo",correoElectronico.Valor }
            };

            return Obtener(param).FirstOrDefault();
        }

        public Usuario? Obtener(string nombre)
        {
            Dictionary<string, object> param = new Dictionary<string, object>()
            {
                {"nombre", nombre }
            };

            return Obtener(param).FirstOrDefault();
        }

        private Usuario Mapeo(DTOUsuario dto)
        {
            Rol rol = repositorioRol.Obtener(dto.IdRol);
            CorreoElectronico correoElectronico = new(dto.Correo);
            return new Usuario(dto.Id, dto.Nombre, dto.Contrasena, rol, correoElectronico);
        }
    }
}
