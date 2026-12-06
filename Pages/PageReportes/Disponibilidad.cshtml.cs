using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageReportes
{
    public class DisponibilidadModel : PageModel
    {
        public DateTime fechaDesde { get; set; } = DateTime.Now.AddDays(-7);
        public DateTime fechaHasta { get; set; } = DateTime.Now;
        public string Mensaje { get; set; } = "";
        public List<TipoEquipamiento> Tipos { get; set; } = new List<TipoEquipamiento>();
        public List<Deposito> Depositos { get; set; } = new List<Deposito>();
        public List<Equipamiento> Equipamientos { get; set; } = new List<Equipamiento>();
        public List<Contratacion> Contrataciones { get; set; } = new List<Contratacion>();
        public bool Consultado { get; set; }
        public void OnGet()
        {
            fechaDesde = DateTime.Now;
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
                if (DateTime.Parse(fechaHasta.ToShortDateString()) < DateTime.Parse(fechaDesde.ToShortDateString()))
                {
                    throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
                }
                Tipos = unaControladora.ListarTiposEquipamiento();
                Depositos = unaControladora.ListarDepositos();
                Equipamientos = unaControladora.ListarEquipamientos();
                Contrataciones = unaControladora.ListarContrataciones();
                Consultado = true;
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
            }
            return Page();
        }
        public int TotalIndividual(int pTipo, int pDeposito)
        {
            int Total = 0;
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito)
                {
                    Total += 1;
                }
            }
            return Total;
        }
        public int ComprometidaIndividual(int pTipo, int pDeposito)
        {
            int Cantidad = 0;
            Controladora unaControladora = new Controladora();
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito
                    && unaControladora.CantidadComprometida(equipo, fechaDesde, fechaHasta, 0, Contrataciones) > 0)
                {
                    Cantidad += 1;
                }
            }
            return Cantidad;
        }
        public int DisponibleIndividual(int pTipo, int pDeposito)
        {
            int Cantidad = 0;
            Controladora unaControladora = new Controladora();
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito)
                {
                    Cantidad += unaControladora.CantidadDisponibleEquipamiento(equipo, fechaDesde, fechaHasta, 0, Contrataciones);
                }
            }
            return Cantidad;
        }
        public int TotalTipo(int pTipo, int pDeposito)
        {
            int Total = 0;
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito)
                {
                    Total += equipo.Cantidad;
                }
            }
            return Total;
        }
        public int ComprometidaTipo(int pTipo, int pDeposito)
        {
            int Cantidad = 0;
            Controladora unaControladora = new Controladora();
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito)
                {
                    Cantidad += unaControladora.CantidadComprometida(equipo, fechaDesde, fechaHasta, 0, Contrataciones);
                }
            }
            return Cantidad;
        }
        public int DisponibleTipo(int pTipo, int pDeposito)
        {
            int Cantidad = 0;
            Controladora unaControladora = new Controladora();
            foreach (Equipamiento equipo in Equipamientos)
            {
                if (equipo.TipoEquipamiento.Id == pTipo && equipo.Deposito.Id == pDeposito)
                {
                    Cantidad += unaControladora.CantidadDisponibleEquipamiento(equipo, fechaDesde, fechaHasta, 0, Contrataciones);
                }
            }
            return Cantidad;
        }
    }
}
