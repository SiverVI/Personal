using ClosedXML.Excel;
using RegistroViaticos.Dominio.ContextoViaticos;

namespace RegistroViaticos.Aplicacion.Comun
{
    public class ServicioDescargas : IServicioDescargas
    {
        public Stream DescargarArchivo(string rutaArchivo)
        {
            byte[] archivoBytes = File.ReadAllBytes(rutaArchivo);

            // Crear un MemoryStream a partir del arreglo de bytes
            MemoryStream stream = new(archivoBytes);

            return stream;
        }

        public Stream DescargarConfronta(IEnumerable<Confronta> elementos)
        {
            // Crear un nuevo libro de Excel
            var workbook = new XLWorkbook();

            // Agregar una hoja al libro
            var worksheet = workbook.Worksheets.Add("Confrontas");

            // Establecer el estilo para la primera fila (encabezados en negritas)
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;

            // Definir encabezados
            worksheet.Cell(1, 1).Value = "Direccion/Subdireccion";
            worksheet.Cell(1, 2).Value = "Oficio";
            worksheet.Cell(1, 3).Value = "Monto Solicitado";
            worksheet.Cell(1, 4).Value = "Monto Comprobado";
            worksheet.Cell(1, 5).Value = "Monto Reintegrado";
            worksheet.Cell(1, 6).Value = "Monto Recuperado";
            worksheet.Cell(1, 7).Value = "Monto Faltante";
            worksheet.Cell(1, 8).Value = "Estado";

            // Llenar datos
            int row = 2;
            foreach (var confronta in elementos)
            {
                worksheet.Cell(row, 1).Value = confronta.Direccion;
                worksheet.Cell(row, 2).Value = confronta.Oficio;
                worksheet.Cell(row, 3).Value = confronta.MontoSolicitado;
                worksheet.Cell(row, 4).Value = confronta.MontoComprobado;
                worksheet.Cell(row, 5).Value = confronta.MontoReintegrado;
                worksheet.Cell(row, 6).Value = confronta.MontoRecuperado;
                worksheet.Cell(row, 7).Value = confronta.MontoFaltante;
                worksheet.Cell(row, 8).Value = confronta.Estado;
                row++;
            }

            // Ajustar el ancho de las columnas automáticamente
            worksheet.Columns().AdjustToContents();

            // Guardar el libro de Excel en un arreglo de bytes
            using MemoryStream memoryStream = new();
            workbook.SaveAs(memoryStream);
            return memoryStream;
        }
    }
}
