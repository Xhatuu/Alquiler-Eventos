using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEvento
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public Evento registro { get; set; } = new Evento();
        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            registro = unaControladora.BuscarEvento(id);
        }
        public IActionResult OnPostModificar()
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
                int Id = int.Parse(Request.Form["id"]);
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEvento(Id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                if (Request.Form["fecha"] == "")
                {
                    throw new Exception("Debe ingresar una fecha válida para el evento.");
                }
                if (!int.TryParse(Request.Form["cantAsistentes"], out _))
                {
                    throw new Exception("La cantidad de asistentes debe ser un número mayor que cero.");
                }
                string Nombre = Request.Form["nombre"];
                string Tipo = Request.Form["tipo"];
                string Ubicacion = Request.Form["ubicacion"];
                string HoraInicio = Request.Form["horaInicio"];
                string HoraFin = Request.Form["horaFin"];
                int CantAsistentes = int.Parse(Request.Form["cantAsistentes"]);
                DateTime Fecha;
                try
                {
                    Fecha = DateTime.Parse(Request.Form["fecha"]);
                }
                catch (Exception)
                {
                    throw new Exception("Debe ingresar una fecha válida para el evento.");
                }
                registro = new Evento(Id, Nombre, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsistentes, Tipo);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
                }
                if (Request.Form["ubicacion"] == "")
                {
                    throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
                }
                if (Request.Form["horaInicio"] == "")
                {
                    throw new Exception("Debe ingresar las horas de inicio y fin del evento.");
                }
                if (Request.Form["horaFin"] == "")
                {
                    throw new Exception("Debe ingresar las horas de inicio y fin del evento.");
                }
                if (Request.Form["tipo"] == "")
                {
                    throw new Exception("Debe ingresar el tipo de evento.");
                }
                if (CantAsistentes <= 0)
                {
                    throw new Exception("La cantidad de asistentes debe ser un número mayor que cero.");
                }
                DateTime Inicio;
                DateTime Fin;
                try
                {
                    Inicio = DateTime.Parse(HoraInicio);
                    Fin = DateTime.Parse(HoraFin);
                }
                catch (Exception)
                {
                    throw new Exception("Debe ingresar horas válidas para el evento.");
                }
                if (Fin <= Inicio)
                {
                    throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");
                }
                if (!unaControladora.ModificarEvento(Id, Nombre, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsistentes, Tipo))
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
