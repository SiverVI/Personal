namespace RegistroViaticos.Dominio.ContextoUsuario
{
    public class Usuario
    {
        public Guid Id { get; }
        public string Nombre { get; }
        public string Contrasena {  get; }
        public Rol Rol { get; }
        public CorreoElectronico CorreoElectronico { get; }

        public Usuario(Guid id, string nombre, string contrasena, Rol rol, CorreoElectronico correoElectronico)
        {
            if(string.IsNullOrEmpty(nombre))
                throw new ArgumentException(nameof(nombre));

            Id = id;
            Nombre = nombre;
            Contrasena = contrasena;
            Rol = rol;
            CorreoElectronico = correoElectronico;
        }
    }
}
