using RegistroViaticos.Dominio.ContextoUsuario;
using System.Security.Cryptography;
using System.Text;

namespace RegistroViaticos.Aplicacion.ContextoUsuario
{
    public class ServicioUsuarios : IServicioUsuarios
    {
        IRepositorioUsuario repositorioUsuario;

        public ServicioUsuarios(IRepositorioUsuario repositorioUsuario)
        {
            this.repositorioUsuario = repositorioUsuario;
        }
        public bool RegistrarUsuario(string nombre, string correo, string contrasena)
        {
            string contrasenaHash = CalcularHash(contrasena);

            Usuario usuario = new(Guid.NewGuid(), nombre, contrasenaHash, Rol.RolUsuario(), new CorreoElectronico(correo));

            repositorioUsuario.Agregar(usuario);

            return true;
        }

        public Usuario? ObtenerUsuario(string nombre, string contrasena)
        {
            var contrasenaHash = CalcularHash(contrasena);


            var usuario = repositorioUsuario.Obtener(nombre);

            if (usuario == null || contrasenaHash != usuario.Contrasena)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");
            return usuario;


        }

        private string CalcularHash(string contrasena)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        public bool CambiarContrasena(string nombre, string contrasena, string nuevaContrasena)
        {
            var usuario = ObtenerUsuario(nombre, contrasena);

            string nuevaContrasenaHash = CalcularHash(nuevaContrasena);

            repositorioUsuario.ActualizarContrasena(usuario.Id, nuevaContrasenaHash);

            return true;
        }
    }
}
