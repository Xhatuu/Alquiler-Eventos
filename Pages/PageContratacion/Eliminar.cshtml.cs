using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class EliminarModel : PageModel
    {
        public Contratacion registro { get; set; } = new Contratacion();
        public string Mensaje { get; set; } = "";
        public void OnGet(int id)
        {
            try
            {
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarContratacion(id);
                if (registro == null)
                {
                    throw new Exception("La contratación no existe.");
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
                    throw new Exception("Debe seleccionar una contratación válida.");
                }
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarContratacion(int.Parse(Request.Form["id"]));
                if (!unaControladora.BajaContratacion(int.Parse(Request.Form["id"])))
                {
                    throw new Exception("La contratación no existe.");
                }
                return Redirect("/PageContratacion/Listar");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
