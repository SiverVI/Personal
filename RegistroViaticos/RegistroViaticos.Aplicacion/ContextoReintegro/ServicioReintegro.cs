using RegistroViaticos.Dominio.ContextoReintegro;

namespace RegistroViaticos.Aplicacion.ContextoReintegro
{
    public class ServicioReintegro : IServicioReintegro
    {
        private readonly IRepositorioReintegro repositorio;

        public ServicioReintegro(IRepositorioReintegro repositorio)
        {
            this.repositorio = repositorio;
        }

        public bool Agregar(Reintegro obj)
        {
            repositorio.Agregar(obj);

            return true;
        }

        public IEnumerable<Reintegro> Obtener()
        {
            return repositorio.Obtener();
        }

        public Reintegro Obtener(Guid id)
        {
            return repositorio.Obtener(id);
        }

        public IEnumerable<Reintegro> ObtenerPorOficio(string oficio)
        {
            return repositorio.ObtenerPorOficio(oficio);
        }
    }
}
