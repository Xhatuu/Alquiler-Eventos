using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEquipamiento
{
    public class ListarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public List<Equipamiento> Registros { get; set; } = new List<Equipamiento>();
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                Registros = unaControladora.ListarEquipamientos();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
