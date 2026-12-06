using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEvento
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public int id { get; set; } = 0;
        public string tipo { get; set; } = "";
        public string nombre { get; set; } = "";
        public DateTime fecha { get; set; } = DateTime.Now;
        public string ubicacion { get; set; } = "";
        public string horaInicio { get; set; } = "";
        public string horaFin { get; set; } = "";
        public string cantAsistentes { get; set; } = "";

        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdEvento();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }

        public IActionResult OnPostAgregar()
        {
            try
            {
                tipo = Request.Form["tipo"].ToString();
                nombre = Request.Form["nombre"].ToString();
                ubicacion = Request.Form["ubicacion"].ToString();
                horaInicio = Request.Form["horaInicio"].ToString();
                horaFin = Request.Form["horaFin"].ToString();
                cantAsistentes = Request.Form["cantAsistentes"].ToString();
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("Debe ingresar un ID numérico válido.");
                }
                id = int.Parse(Request.Form["id"]);

                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
                }
                if (Request.Form["ubicacion"] == "")
                {
                    throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
                }
                if (Request.Form["fecha"] == "")
                {
                    throw new Exception("Debe ingresar una fecha válida para el evento.");
                }
                if (Request.Form["horaInicio"] == "")
                {
                    throw new Exception("Debe ingresar las horas de inicio y fin del evento.");
                }
                if (Request.Form["horaFin"] == "")
                {
                    throw new Exception("Debe ingresar las horas de inicio y fin del evento.");
                }
                if (!int.TryParse(cantAsistentes, out _))
                {
                    throw new Exception("La cantidad de asistentes debe ser un número mayor que cero.");
                }
                if (int.Parse(cantAsistentes) <= 0)
                {
                    throw new Exception("La cantidad de asistentes debe ser un número mayor que cero.");
                }
                DateTime Fecha;
                try
                {
                    Fecha = DateTime.Parse(Request.Form["fecha"]);
                }
                catch (Exception)
                {
                    throw new Exception("Debe ingresar una fecha válida para el evento.");
                }
                if (Request.Form["tipo"] == "")
                {
                    throw new Exception("Debe ingresar el tipo de evento.");
                }

                DateTime HoraInicio;
                DateTime HoraFin;
                try
                {
                    HoraInicio = DateTime.Parse(horaInicio);
                    HoraFin = DateTime.Parse(horaFin);
                }
                catch (Exception)
                {
                    throw new Exception("Debe ingresar horas válidas para el evento.");
                }
                if (HoraFin <= HoraInicio)
                {
                    throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");
                }
                fecha = Fecha;
                Controladora unaControladora = new Controladora();
                Evento unEvento = new Evento(id, nombre, Fecha, ubicacion, horaInicio, horaFin, int.Parse(cantAsistentes), tipo);
                if (!unaControladora.AltaEvento(unEvento))
                {
                    throw new Exception("Ya existe un evento con ese ID.");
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
