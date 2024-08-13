using RegistroViaticos.Dominio.ContextoUsuario;

namespace RegistroViaticos.Aplicacion.ContextoUsuario
{
    public interface IServicioUsuarios
    {
        Usuario? ObtenerUsuario(string nombre, string contrasena);
        bool RegistrarUsuario(string nombre, string correo, string contrasena);

        bool CambiarContrasena(string nombre, string contrasena, string nuevaContrasena);
    }
}
