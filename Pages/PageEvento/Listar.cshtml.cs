using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEvento
{
    public class ListarModel : PageModel
    {
        public List<Evento> Registros { get; set; } = new List<Evento>();
        public string Mensaje { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                Registros = unaControladora.ListarEventos();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
