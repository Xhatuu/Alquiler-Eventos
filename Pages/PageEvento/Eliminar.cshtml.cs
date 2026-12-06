using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEvento
{
    public class EliminarModel : PageModel
    {
        public Evento registro { get; set; } = new Evento();
        public string Mensaje { get; set; } = "";

        public void OnGet(int id)
        {
            try
            {
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEvento(id);
                if (registro == null)
                {
                    throw new Exception("El evento no existe.");
                }
            }
            catch (Exception Error)
            {
                registro = null;
                Mensaje = Error.Message;
            }
        }
        public IActionResult OnPostEliminar()
        {
            try
            {
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El ID debe ser un numero.");
                }
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEvento(int.Parse(Request.Form["id"]));
                if (!unaControladora.BajaEvento(int.Parse(Request.Form["id"])))
                {
                    throw new Exception("El evento no existe.");
                }
                return Redirect("/PageEvento/Listar");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
