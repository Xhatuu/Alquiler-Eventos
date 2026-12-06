using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class AltaModel : PageModel
    {
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<Evento> Eventos { get; set; } = new List<Evento>();
        public List<Equipamiento> Equipamientos { get; set; } = new List<Equipamiento>();
        public List<LineaContratacion> LineasContratacion { get; set; } = new List<LineaContratacion>();
        public string Mensaje { get; set; } = "";
        public Contratacion Contratacion { get; set; } = new Contratacion();
        public int idCliente { get; set; }
        public int idEvento { get; set; }
        public int idEquipamiento { get; set; }
        public int Cantidad { get; set; }
        public double Total { get; set; }

        public void OnGet()
        {
            Contratacion = new Contratacion();
            CargarDatos();
        }
        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            Clientes = unaControladora.ListarClientes();
            Eventos = unaControladora.ListarEventos();
            Equipamientos = unaControladora.ListarEquipamientos();
            LineasContratacion = unaControladora.ListarLineasContratacion();
            Contratacion.Id = unaControladora.ProximoIdContratacion();
            Total = 0;
            foreach (LineaContratacion unaLinea in LineasContratacion)
            {
                Total += unaLinea.SubTotal;
            }
        }
        public IActionResult OnPostAgregarLinea()
        {
            try
            {
                CargarDatos();
                if (Request.Form["idCliente"] != "")
                {
                    idCliente = int.Parse(Request.Form["idCliente"]);
                }
                if (Request.Form["idEvento"] != "")
                {
                    idEvento = int.Parse(Request.Form["idEvento"]);
                }
                Contratacion.Fecha = DateTime.Parse(Request.Form["fecha"]);
                Contratacion.FechaInicio = DateTime.Parse(Request.Form["fechaInicio"]);
                Contratacion.FechaFin = DateTime.Parse(Request.Form["fechaFin"]);
                Contratacion.EstadoSolicitud = Request.Form["estadoSolicitud"];
                if (Request.Form["idEquipamiento"] == "")
                {
                    throw new Exception("Debe seleccionar un equipamiento.");
                }
                if (!int.TryParse(Request.Form["idEquipamiento"], out _))
                {
                    throw new Exception("El ID del equipamiento debe ser un numero.");
                }
                if (Request.Form["cantidad"] == "")
                {
                    throw new Exception("Debe ingresar la cantidad.");
                }
                if (!int.TryParse(Request.Form["cantidad"], out _))
                {
                    throw new Exception("La cantidad debe ser un numero.");
                }
                idEquipamiento = int.Parse(Request.Form["idEquipamiento"]);
                Cantidad = int.Parse(Request.Form["cantidad"]);
                Controladora unaControladora = new Controladora();
                Equipamiento unEquipamiento = unaControladora.BuscarEquipamiento(idEquipamiento);
                if (unEquipamiento == null)
                {
                    throw new Exception("El equipamiento no existe.");
                }
                if (Cantidad <= 0)
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }
                foreach (LineaContratacion unaLinea in LineasContratacion)
                {
                    if (unaLinea.Equipamiento.Id == idEquipamiento)
                    {
                        throw new Exception("El equipamiento ya fue agregado a la contratación.");
                    }
                }
                if (unEquipamiento.TipoEquipamiento.Individualizado && Cantidad != 1)
                {
                    throw new Exception("La cantidad de un equipamiento individualizado debe ser uno.");
                }
                if (Contratacion.EstadoSolicitud == "Aprobada")
                {
                    int Disponible = unaControladora.CantidadDisponibleEquipamiento(unEquipamiento, Contratacion.FechaInicio, Contratacion.FechaFin, 0, unaControladora.ListarContrataciones());
                    if (Disponible < Cantidad)
                    {
                        throw new Exception("No hay suficiente disponibilidad en las fechas seleccionadas. Disponible: " + Disponible);
                    }
                }
                double Precio = unEquipamiento.TipoEquipamiento.PrecioAlquiler;
                double SubTotal = Precio * Cantidad;
                LineaContratacion nuevaLinea = new LineaContratacion(LineasContratacion.Count + 1, unEquipamiento, Cantidad, Precio, SubTotal);
                unaControladora.AltaLineaContratacion(nuevaLinea);
                Total += SubTotal;
                idEquipamiento = 0;
                Cantidad = 0;
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }
        public IActionResult OnPostQuitarLinea()
        {
            try
            {
                CargarDatos();
                if (Request.Form["idCliente"] != "")
                {
                    idCliente = int.Parse(Request.Form["idCliente"]);
                }
                if (Request.Form["idEvento"] != "")
                {
                    idEvento = int.Parse(Request.Form["idEvento"]);
                }
                Contratacion.Fecha = DateTime.Parse(Request.Form["fecha"]);
                Contratacion.FechaInicio = DateTime.Parse(Request.Form["fechaInicio"]);
                Contratacion.FechaFin = DateTime.Parse(Request.Form["fechaFin"]);
                Contratacion.EstadoSolicitud = Request.Form["estadoSolicitud"];
                if (Request.Form["idLinea"] == "")
                {
                    throw new Exception("Debe seleccionar una línea.");
                }
                if (!int.TryParse(Request.Form["idLinea"], out _))
                {
                    throw new Exception("El ID de la línea debe ser un numero.");
                }
                int IdLinea = int.Parse(Request.Form["idLinea"]);
                Controladora unaControladora = new Controladora();
                if (!unaControladora.BajaLineaContratacion(IdLinea))
                {
                    throw new Exception("La línea no existe.");
                }
                CargarDatos();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }
        public IActionResult OnPostCancelar()
        {
            Controladora unaControladora = new Controladora();
            unaControladora.LimpiarLineasContratacion();
            return Redirect("/PageContratacion/Listar");
        }
        public IActionResult OnPostAgregarContratacion()
        {
            try
            {
                CargarDatos();
                if (Request.Form["idCliente"] != "")
                {
                    idCliente = int.Parse(Request.Form["idCliente"]);
                }
                if (Request.Form["idEvento"] != "")
                {
                    idEvento = int.Parse(Request.Form["idEvento"]);
                }
                Contratacion.Fecha = DateTime.Parse(Request.Form["fecha"]);
                Contratacion.FechaInicio = DateTime.Parse(Request.Form["fechaInicio"]);
                Contratacion.FechaFin = DateTime.Parse(Request.Form["fechaFin"]);
                Contratacion.EstadoSolicitud = Request.Form["estadoSolicitud"];
                if (Request.Form["idCliente"] == "")
                {
                    throw new Exception("Debe seleccionar un cliente.");
                }
                if (Request.Form["idEvento"] == "")
                {
                    throw new Exception("Debe seleccionar un evento.");
                }
                if (Request.Form["estadoSolicitud"] == "")
                {
                    throw new Exception("Debe ingresar el estado de la solicitud.");
                }
                Controladora unaControladora = new Controladora();
                Cliente unCliente = unaControladora.BuscarCliente(idCliente);
                Evento unEvento = unaControladora.BuscarEvento(idEvento);
                if (unCliente == null)
                {
                    throw new Exception("Debe seleccionar un cliente y un evento existentes.");
                }
                if (unEvento == null)
                {
                    throw new Exception("Debe seleccionar un cliente y un evento existentes.");
                }
                Contratacion.Cliente = unCliente;
                Contratacion.Evento = unEvento;
                Contratacion.LineasContratacion = new List<LineaContratacion>(unaControladora.ListarLineasContratacion());
                Contratacion.Total = Total;
                if (!unaControladora.AltaContratacion(Contratacion))
                {
                    throw new Exception("Ya existe una contratación con ese ID.");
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
