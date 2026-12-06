using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages
{
    public class IndexModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                unaControladora.CargarListas();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
