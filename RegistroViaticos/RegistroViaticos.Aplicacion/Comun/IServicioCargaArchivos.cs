namespace RegistroViaticos.Aplicacion.Comun
{
    public interface IServicioCargaArchivos
    {
        string CargarArchivo(Stream archivo, string name, string oficio);
        Stream ObtenerArchivo(string nombreArchivo, string oficio); 
    }
}
