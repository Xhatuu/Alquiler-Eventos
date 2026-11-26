using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class DetalleModel : PageModel
    {
        public Contratacion registro { get; set; } = new Contratacion();
        public string Mensaje { get; set; } = "";
        [BindProperty] public string estadoSolicitud { get; set; } = "";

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
                estadoSolicitud = registro.EstadoSolicitud;
            }
            catch (Exception Error)
            {
                registro = null;
                Mensaje = Error.Message;
            }
        }
        public IActionResult OnPostCambiarEstado()
        {
            try
            {
                if (!int.TryParse(Request.Form["id"], out _) || int.Parse(Request.Form["id"]) <= 0)
                {
                    throw new Exception("Debe seleccionar una contratación válida.");
                }
                int Id = int.Parse(Request.Form["id"]);
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarContratacion(Id);
                if (!unaControladora.ModificarEstadoSolicitud(Id, estadoSolicitud))
                {
                    throw new Exception("La contratación no existe.");
                }
                return Redirect("/PageContratacion/Detalle?id=" + Id);
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
