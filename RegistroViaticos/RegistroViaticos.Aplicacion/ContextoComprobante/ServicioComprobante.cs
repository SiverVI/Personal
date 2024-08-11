using RegistroViaticos.Dominio.ContextoComprobante;

namespace RegistroViaticos.Aplicacion.ContextoComprobante
{
    public class ServicioComprobante : IServicioComprobante
    {
        private readonly IRepositorioComprobante repositorioComprobante;
        private readonly IRepositorioCLC repositorioCLC;

        public ServicioComprobante(IRepositorioComprobante repositorioComprobante, IRepositorioCLC repositorioCLC)
        {
            this.repositorioComprobante = repositorioComprobante;
            this.repositorioCLC = repositorioCLC;
        }

        public bool Agregar(Comprobante obj)
        {
            repositorioComprobante.Agregar(obj);

            return true;
        }

        public IEnumerable<Comprobante> Obtener()
        {
            return repositorioComprobante.Obtener();
        }

        public Comprobante Obtener(string id)
        {
            return repositorioComprobante.Obtener(id);
        }

        public CLC? ObtenerCLC(string id)
        {
            return repositorioCLC.Obtener(long.Parse(id));
        }

        public IEnumerable<Comprobante> ObtenerPorCLC(string clc)
        {
            var comprobantes = repositorioComprobante.Obtener();
            return comprobantes.Where(x=>x.CLC.Contains(clc));
        }

        public IEnumerable<Comprobante> ObtenerPorOficio(string oficio)
        {
            return repositorioComprobante.ObtenerPorOficio(oficio);
        }
    }
}
