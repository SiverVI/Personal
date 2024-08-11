using RegistroViaticos.Dominio.ContextoViaticos;

namespace RegistroViaticos.Aplicacion.ContextoViaticos
{
    public class ServicioViaticos : IServicioViaticos
    {
        private readonly IRepositorioViaticos repositorio;
        private readonly IRepositorioConfronta repositorioConfronta;

        public ServicioViaticos(IRepositorioViaticos repositorioViaticos, IRepositorioConfronta repositorioConfronta)
        {
            repositorio = repositorioViaticos;
            this.repositorioConfronta = repositorioConfronta;
        }

        public bool Agregar(Viaticos obj)
        {

            repositorio.Agregar(obj);

            return true;
        }

        public IEnumerable<Viaticos> Obtener()
        {
            var lista = repositorio.Obtener();
            
            return lista;
        }

        public IEnumerable<string> ObtenerNoViaticos()
        {
            IEnumerable<Viaticos> viaticos = repositorio.Obtener();
            return viaticos.Select(x => x.Oficio);
        }

        public Viaticos Obtener(string id)
        {
            return repositorio.Obtener(id);
        }

        public IEnumerable<Confronta> ObtenerConfronta()
        {
            var lista = repositorioConfronta.Obtener();

            return lista;
        }
    }
}
