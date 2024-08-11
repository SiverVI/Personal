using Dapper;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Infraestructura.Comun.DTOs;
using System.Data;

namespace RegistroViaticos.Infraestructura.Comun
{
    public class RepositorioCAT_CapituloSQL : IRepositorioCAT_Capitulo
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public RepositorioCAT_CapituloSQL(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        public IEnumerable<CAT_Capitulo> Obtener()
        {
            DynamicParameters parameters = new DynamicParameters();
            string sp = "[dbo].[ObtenerCAT_Capitulos]";

            List<CAT_Capitulo> capitulos = new List<CAT_Capitulo>();

            try
            {
                var lista = unidadDeTrabajo.Conexion.Query<DTOCAT_Capitulo>(sp, commandType: CommandType.StoredProcedure);
                foreach (var item in lista)
                {
                    capitulos.Add(new(item.Capitulo, item.Descripcion));
                }
                return capitulos;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
