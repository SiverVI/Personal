namespace RegistroViaticos.Infraestructura.ContextoUsuario
{
    public class DTOUsuario
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; }
        public string Contrasena {  get; set; }
        public Guid IdRol { get; set; }
        public string Correo {  get; set; }
    }
}
