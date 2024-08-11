using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.Comun
{
    public class RepositorioCAT_DireccionSQL : IRepositorioCAT_Direccion
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioCAT_DireccionSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public IEnumerable<CAT_Direccion> Obtener()
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerCAT_Direcciones]";

            List<CAT_Direccion> direcciones = new();
            try
            {
                var lista = unidadDeTrabajo.Conexion.Query<DTOCAT_Direcciones>(sp, commandType: CommandType.StoredProcedure);
                foreach (var item in lista)
                {
                    direcciones.Add(new(item.ID, item.Clave, item.Descripcion));
                }
                return direcciones;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
