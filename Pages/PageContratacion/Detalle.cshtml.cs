using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class DetalleModel : PageModel
    {
        public Contratacion registro { get; set; } = new Contratacion();
        public string Mensaje { get; set; } = "";
        public string estadoSolicitud { get; set; } = "";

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
                estadoSolicitud = Request.Form["estadoSolicitud"].ToString();
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("Debe seleccionar una contratación válida.");
                }
                if (Request.Form["estadoSolicitud"] == "")
                {
                    throw new Exception("Debe ingresar el estado de la solicitud.");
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
