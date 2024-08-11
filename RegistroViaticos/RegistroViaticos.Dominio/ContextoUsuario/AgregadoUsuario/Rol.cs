namespace RegistroViaticos.Dominio.ContextoUsuario
{
    public class Rol
    {
        public Guid Id { get; }
        public string Nombre { get; }
        public Rol(Guid id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }

        public static Rol RolUsuario()
        {
            return new Rol(new Guid("00000000-0000-0000-0000-000000000002"), "Capturador");
        }
    }
}
