using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEvento
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public Evento registro { get; set; } = new Evento();
        [BindProperty] public string id { get; set; } = "";
        [BindProperty] public string nombre { get; set; } = "";
        [BindProperty] public DateTime fecha { get; set; } = DateTime.Now;
        [BindProperty] public string ubicacion { get; set; } = "";
        [BindProperty] public string horaInicio { get; set; } = "";
        [BindProperty] public string horaFin { get; set; } = "";
        [BindProperty] public string cantAsistentes { get; set; } = "";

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
                this.id = registro.Id.ToString();
                nombre = registro.Nombre;
                fecha = registro.Fecha;
                ubicacion = registro.Ubicacion;
                horaInicio = registro.HoraInicio.ToString();
                horaFin = registro.HoraFin.ToString();
                cantAsistentes = registro.CantAsistentes.ToString();
            }
            catch (Exception Error)
            {
                registro = null;
                Mensaje = Error.Message;
            }
        }

        public IActionResult OnPostModificar()
        {
            try
            {
                if (!int.TryParse(id, out _) || int.Parse(id) <= 0)
                {
                    throw new Exception("Debe ingresar un ID numérico mayor que cero.");
                }
                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(ubicacion))
                {
                    throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
                }
                if (Request.Form["fecha"] == "")
                {
                    throw new Exception("Debe ingresar una fecha válida para el evento.");
                }
                if (string.IsNullOrEmpty(horaInicio) || string.IsNullOrEmpty(horaFin))
                {
                    throw new Exception("Debe ingresar las horas de inicio y fin del evento.");
                }
                if (!int.TryParse(cantAsistentes, out _) || int.Parse(cantAsistentes) <= 0)
                {
                    throw new Exception("La cantidad de asistentes debe ser un número mayor que cero.");
                }
                Controladora unaControladora = new Controladora();
                if (!unaControladora.ModificarEvento(int.Parse(id), nombre, DateTime.Parse(Request.Form["fecha"]), ubicacion, horaInicio, horaFin, int.Parse(cantAsistentes)))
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
