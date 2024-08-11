using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RegistroViaticos.Dominio.ContextoUsuario;

namespace RegistroViaticos.Models
{
    public abstract class SesionController : Controller
    {
        public Usuario? Usuario
        {
            get
            {
                var json = HttpContext.Session.GetString("Usuario");
                return json == null ? null : JsonConvert.DeserializeObject<Usuario>(json);
            }
            set
            {
                string json = JsonConvert.SerializeObject(value);
                HttpContext.Session.SetString("Usuario", json);
            }
        }

        public string? Mensaje
        {
            get
            {
                return HttpContext.Session.GetString("Mensaje");
            }
            set
            {
                HttpContext.Session.SetString("Mensaje",value);
            }
        }
    }
}
