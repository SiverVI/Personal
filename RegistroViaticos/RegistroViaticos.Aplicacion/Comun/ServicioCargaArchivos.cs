using RegistroViaticos.Dominio.Comun;

namespace RegistroViaticos.Aplicacion.Comun
{
    public class ServicioCargaArchivos : IServicioCargaArchivos
    {
        private readonly IAppSettings _appSettings;
        public ServicioCargaArchivos (IAppSettings appSettings)
        {
            _appSettings = appSettings;
        }

        public string CargarArchivo(Stream archivo, string name, string oficio)
        {
            string nombreArchivo = $"{oficio.Replace('/','_')}_{name}";
            string rutaArchivo = $"{_appSettings.RutadeArchivosCargados()}\\{nombreArchivo}";

            if (!Directory.Exists(_appSettings.RutadeArchivosCargados()))
            {
                Directory.CreateDirectory(_appSettings.RutadeArchivosCargados());
            }

            if(File.Exists(rutaArchivo))
            {
                File.Delete(rutaArchivo);
            }
            using var stream = File.Create(rutaArchivo);
            archivo.Seek(0, SeekOrigin.Begin);
            archivo.CopyTo(stream);

            return rutaArchivo;
        }

        public Stream ObtenerArchivo(string nombreArchivo, string oficio)
        {
            throw new NotImplementedException();
        }
    }
}
