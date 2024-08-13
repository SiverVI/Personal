namespace RegistroViaticos.Dominio.ContextoUsuario
{
    public interface IRepositorioUsuario : IRepositorio<Usuario,Guid>
    {
        Usuario? Obtener(CorreoElectronico correoElectronico);
        Usuario? Obtener(string nombre);
        void ActualizarContrasena(Guid id, string contrasena);
    }
}
