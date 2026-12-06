using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageReportes
{
    public class EquipamientoMasAlquiladoModel : PageModel
    {
        public DateTime fechaDesde { get; set; } = DateTime.Now.AddDays(-7);
        public DateTime fechaHasta { get; set; } = DateTime.Now;
        public string Mensaje { get; set; } = "";
        public bool Consultado { get; set; }
        public List<TipoEquipamiento> Tipos { get; set; } = new List<TipoEquipamiento>();
        public List<Contratacion> Contrataciones { get; set; } = new List<Contratacion>();
        public string MasAlquilado { get; set; } = "";
        public void OnGet()
        {
        }
        public IActionResult OnPostListar()
        {
            try
            {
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
                if (fechaHasta < fechaDesde)
                {
                    throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
                }
                Tipos = unaControladora.ListarTiposEquipamiento();
                Contrataciones = unaControladora.ListarContratacionesXFecha(fechaDesde, fechaHasta);
                double MayorCantidad = 0;
                foreach (TipoEquipamiento unTipo in Tipos)
                {
                    double Cantidad = CantidadAlquilada(unTipo.Id);
                    if (Cantidad > MayorCantidad)
                    {
                        MayorCantidad = Cantidad;
                        MasAlquilado = unTipo.Nombre;
                    }
                    else if (Cantidad > 0 && Cantidad == MayorCantidad)
                    {
                        MasAlquilado += ", " + unTipo.Nombre;
                    }
                }
                Consultado = true;
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }
        public double CantidadAlquilada(int pIdTipo)
        {
            return new Controladora().CantidadAlquiladaTipo(pIdTipo, Contrataciones);
        }
        public int CantidadContrataciones(int pIdTipo)
        {
            return new Controladora().CantidadContratacionesTipo(pIdTipo, Contrataciones);
        }
    }
}
