namespace RegistroViaticos.Dominio.ContextoUsuario
{
    public interface IRepositorioRol
    {
        Rol Obtener(Guid id);
        IEnumerable<Rol> Obtener(Dictionary<string, object>? parametros = null);
    }
}
