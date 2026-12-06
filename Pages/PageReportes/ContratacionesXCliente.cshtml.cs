using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageReportes
{
    public class ContratacionesXClienteModel : PageModel
    {
        public DateTime fechaDesde { get; set; } = DateTime.Now.AddDays(-7);
        public DateTime fechaHasta { get; set; } = DateTime.Now;
        public string Mensaje { get; set; } = "";
        public bool Consultado { get; set; }
        public int idCliente { get; set; }
        public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        public List<Contratacion> Contrataciones { get; set; } = new List<Contratacion>();
        public double TotalCliente { get; set; }
        public void OnGet()
        {
            try
            {
                Clientes = new Controladora().ListarClientes();
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
        }
        public IActionResult OnPostListar()
        {
            try
            {
                Clientes = new Controladora().ListarClientes();
                if (!int.TryParse(Request.Form["idCliente"], out _))
                {
                    throw new Exception("Debe seleccionar un cliente.");
                }
                idCliente = int.Parse(Request.Form["idCliente"]);
                if (idCliente <= 0)
                {
                    throw new Exception("Debe seleccionar un cliente.");
                }
                if (Request.Form["fechaDesde"] == "")
                {
                    throw new Exception("Debe ingresar fechas válidas para el reporte.");
                }
                if (Request.Form["fechaHasta"] == "")
                {
                    throw new Exception("Debe ingresar fechas válidas para el reporte.");
                }
                try
                {
                    fechaDesde = DateTime.Parse(Request.Form["fechaDesde"]);
                    fechaHasta = DateTime.Parse(Request.Form["fechaHasta"]);
                }
                catch (Exception)
                {
                    throw new Exception("Debe ingresar fechas válidas para el reporte.");
                }
                Controladora unaControladora = new Controladora();
                if (DateTime.Parse(fechaHasta.ToShortDateString()) < DateTime.Parse(fechaDesde.ToShortDateString()))
                {
                    throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
                }
                Contrataciones = unaControladora.ListarContratacionesXCliente(idCliente, fechaDesde, fechaHasta);
                foreach (Contratacion unaContratacion in Contrataciones)
                {
                    TotalCliente += unaContratacion.Total;
                }
                Consultado = true;
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }
    }
}
