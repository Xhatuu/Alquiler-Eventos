using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageTipoEquipamiento
{
    public class ListarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public List<TipoEquipamiento> Tipos { get; set; } = new List<TipoEquipamiento>();
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                Tipos = unaControladora.ListarTiposEquipamiento();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
    }
}
