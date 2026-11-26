using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class ListarModel : PageModel
    {
        public List<Contratacion> Registros { get; set; } = new List<Contratacion>();
        public string Mensaje { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                Registros = unaControladora.ListarContrataciones();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
