using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageDeposito
{
    public class ListarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public List<Deposito> Registros { get; set; } = new List<Deposito>();
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                Registros = unaControladora.ListarDepositos();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
