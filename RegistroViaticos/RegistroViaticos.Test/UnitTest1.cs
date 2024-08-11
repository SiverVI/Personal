using RegistroViaticos.Aplicacion.ContextoUsuario;
using RegistroViaticos.Dominio.Comun;
using RegistroViaticos.Dominio.ContextoUsuario;
using RegistroViaticos.Infraestructura.Comun;
using RegistroViaticos.Infraestructura.ContextoUsuario;

namespace RegistroViaticos.Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void RegistrarUsuarioTest()
        {
            IAppSettings appSettings = new AppSettingsTest();
            IFabricaConexionBaseDatos fabricaConexionBaseDatos = new FabricaConexionBaseDatos(appSettings);
            IUnidadDeTrabajo unidadDeTrabajo = new UnidadDeTrabajoSql(fabricaConexionBaseDatos);
            IRepositorioRol repositorioRol = new RepositorioRolSQL(unidadDeTrabajo);
            IRepositorioUsuario repositorioUsuario = new RepositorioUsuarioSQL(unidadDeTrabajo, repositorioRol);
            IServicioUsuarios servicioUsuarios = new ServicioUsuarios(repositorioUsuario);

            string nombre = "Daniel Cortés";
            string correo = "daniel.cortes@superissste.gob.mx";
            string contrasena = "admin123";

            var resultado = servicioUsuarios.RegistrarUsuario(nombre,correo,contrasena);

            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void ObtenerUsuarioTest()
        {
            IAppSettings appSettings = new AppSettingsTest();
            IFabricaConexionBaseDatos fabricaConexionBaseDatos = new FabricaConexionBaseDatos(appSettings);
            IUnidadDeTrabajo unidadDeTrabajo = new UnidadDeTrabajoSql(fabricaConexionBaseDatos);
            IRepositorioRol repositorioRol = new RepositorioRolSQL(unidadDeTrabajo);
            IRepositorioUsuario repositorioUsuario = new RepositorioUsuarioSQL(unidadDeTrabajo, repositorioRol);
            IServicioUsuarios servicioUsuarios = new ServicioUsuarios(repositorioUsuario);

            string nombre = "Daniel Cortés";
            string contrasena = "admin123";

            var usuario = servicioUsuarios.ObtenerUsuario(nombre, contrasena);

            Assert.IsNotNull(usuario);
        }
    }
}