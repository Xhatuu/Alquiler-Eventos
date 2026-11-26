using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageContratacion
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<Evento> Eventos { get; set; } = new List<Evento>();
        public List<Equipamiento> Equipamientos { get; set; } = new List<Equipamiento>();
        public double Total { get; set; }

        [BindProperty] public string id { get; set; } = "";
        [BindProperty] public DateTime fecha { get; set; } = DateTime.Now;
        [BindProperty] public string idCliente { get; set; } = "";
        [BindProperty] public string idEvento { get; set; } = "";
        [BindProperty] public DateTime fechaInicio { get; set; } = DateTime.Now;
        [BindProperty] public DateTime fechaFin { get; set; } = DateTime.Now;
        [BindProperty] public string estadoSolicitud { get; set; } = "Aprobada";
        [BindProperty] public string observaciones { get; set; } = "";
        [BindProperty] public string idEquipamiento { get; set; } = "";
        [BindProperty] public string cantidad { get; set; } = "";
        public List<LineaContratacion> LineasContratacion { get; set; } = new List<LineaContratacion>();

        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                unaControladora.LimpiarLineasContratacion();
                CargarDatos();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }

        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            Clientes = unaControladora.ListarClientes();
            Eventos = unaControladora.ListarEventos();
            Equipamientos = unaControladora.ListarEquipamientos();
            LineasContratacion = unaControladora.ListarLineasContratacion();
        }

        private void CargarLineas()
        {
            Total = 0;
            foreach (LineaContratacion unaLinea in LineasContratacion)
            {
                Equipamiento unEquipamiento = null;
                foreach (Equipamiento unEquipo in Equipamientos)
                {
                    if (unEquipo.Id == unaLinea.Equipamiento.Id)
                    {
                        unEquipamiento = unEquipo;
                    }
                }
                if (unEquipamiento == null)
                {
                    throw new Exception("Uno de los equipamientos seleccionados no existe.");
                }
                if (unaLinea.Cantidad <= 0)
                {
                    throw new Exception("La cantidad debe ser mayor que cero.");
                }
                unaLinea.Equipamiento = unEquipamiento;
                unaLinea.Precio = unEquipamiento.TipoEquipamiento.PrecioAlquiler;
                unaLinea.SubTotal = unaLinea.Precio * unaLinea.Cantidad;
                Total += unaLinea.SubTotal;
            }
        }

        public IActionResult OnPostAgregarLinea()
        {
            try
            {
                CargarDatos();
                CargarLineas();
                if (!int.TryParse(idEquipamiento, out _) || int.Parse(idEquipamiento) <= 0)
                {
                    throw new Exception("Debe seleccionar un equipamiento.");
                }
                if (!int.TryParse(cantidad, out _) || int.Parse(cantidad) <= 0)
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }
                Equipamiento unEquipamiento = null;
                foreach (Equipamiento unEquipo in Equipamientos)
                {
                    if (unEquipo.Id == int.Parse(idEquipamiento))
                    {
                        unEquipamiento = unEquipo;
                    }
                }
                if (unEquipamiento == null)
                {
                    throw new Exception("El equipamiento no existe.");
                }
                foreach (LineaContratacion unaLinea in LineasContratacion)
                {
                    if (unaLinea.Equipamiento.Id == unEquipamiento.Id)
                    {
                        throw new Exception("El equipamiento ya fue agregado a la contratación.");
                    }
                }
                if (unEquipamiento.TipoEquipamiento.Individualizado && int.Parse(cantidad) != 1)
                {
                    throw new Exception("La cantidad de un equipamiento individualizado debe ser uno.");
                }
                double Precio = unEquipamiento.TipoEquipamiento.PrecioAlquiler;
                if (Precio < 0)
                {
                    throw new Exception("El precio de alquiler no puede ser negativo.");
                }
                LineaContratacion nuevaLinea = new LineaContratacion(LineasContratacion.Count + 1, unEquipamiento, int.Parse(cantidad), Precio, Precio * int.Parse(cantidad));
                Controladora unaControladora = new Controladora();
                unaControladora.AltaLineaContratacion(nuevaLinea);
                Total += nuevaLinea.SubTotal;
                idEquipamiento = "";
                cantidad = "";
                ModelState.Remove("idEquipamiento");
                ModelState.Remove("cantidad");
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
                CargarLineas();
                if (!int.TryParse(Request.Form["idLinea"], out _))
                {
                    throw new Exception("Debe seleccionar una línea válida.");
                }
                LineaContratacion LineaAEliminar = null;
                foreach (LineaContratacion unaLinea in LineasContratacion)
                {
                    if (unaLinea.Id == int.Parse(Request.Form["idLinea"]))
                    {
                        LineaAEliminar = unaLinea;
                    }
                }
                if (LineaAEliminar == null)
                {
                    throw new Exception("La línea no existe.");
                }
                Controladora unaControladora = new Controladora();
                unaControladora.BajaLineaContratacion(LineaAEliminar.Id);
                CargarLineas();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }

        public IActionResult OnPostAgregarContratacion()
        {
            try
            {
                CargarDatos();
                CargarLineas();
                if (!int.TryParse(id, out _) || int.Parse(id) <= 0)
                {
                    throw new Exception("Debe ingresar un ID numérico mayor que cero.");
                }
                if (Request.Form["fecha"] == "" || Request.Form["fechaInicio"] == "" || Request.Form["fechaFin"] == "")
                {
                    throw new Exception("Debe ingresar la fecha de contratación y las fechas del alquiler.");
                }
                if (!int.TryParse(idCliente, out _) || int.Parse(idCliente) <= 0)
                {
                    throw new Exception("Debe seleccionar un cliente.");
                }
                if (!int.TryParse(idEvento, out _) || int.Parse(idEvento) <= 0)
                {
                    throw new Exception("Debe seleccionar un evento.");
                }
                Controladora unaControladora = new Controladora();
                Cliente unCliente = unaControladora.BuscarCliente(int.Parse(idCliente));
                Evento unEvento = unaControladora.BuscarEvento(int.Parse(idEvento));
                if (unCliente == null || unEvento == null)
                {
                    throw new Exception("Debe seleccionar un cliente y un evento existentes.");
                }
                string Observaciones = "";
                if (observaciones != null)
                {
                    Observaciones = observaciones;
                }
                Contratacion unaContratacion = new Contratacion(int.Parse(id), DateTime.Parse(Request.Form["fecha"]), unCliente, unEvento, DateTime.Parse(Request.Form["fechaInicio"]), DateTime.Parse(Request.Form["fechaFin"]), estadoSolicitud, new List<LineaContratacion>(unaControladora.ListarLineasContratacion()), Total, Observaciones);
                if (!unaControladora.AltaContratacion(unaContratacion))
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
