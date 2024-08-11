using System.Text.RegularExpressions;

namespace RegistroViaticos.Dominio.ContextoUsuario
{
    public class CorreoElectronico
    {
        public string Valor { get; }

        public CorreoElectronico(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                throw new ArgumentNullException(nameof(valor));

            if (!Regex.IsMatch(valor, @"^[a-zA-Z0-9\._-]+@[a-zA-Z0-9\.-]+(\.[a-zA-Z]{2,6})+$"))
                throw new ArgumentException("No es un correo electrónico válido");

            Valor = valor;
        }
    }
}
