using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEquipamiento
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public int id { get; set; } = 0;
        public string cantidad { get; set; } = "1";
        public string codigo { get; set; } = "";
        public string estado { get; set; } = "";
        public string observaciones { get; set; } = "";
        public string idDeposito { get; set; } = "";
        public string idTipoEquipamiento { get; set; } = "";
        public List<Deposito> Depositos { get; set; } = new List<Deposito>();
        public List<TipoEquipamiento> TiposEquipamiento { get; set; } = new List<TipoEquipamiento>();
        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            Depositos = unaControladora.ListarDepositos();
            TiposEquipamiento = unaControladora.ListarTiposEquipamiento();
        }
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdEquipamiento();
                CargarDatos();
                if (Depositos != null && Depositos.Any())
                {
                    if (TiposEquipamiento != null && TiposEquipamiento.Any())
                    {
                        Mensaje = "";
                    }
                    else
                    {
                        Mensaje = "Debe cargar un tipo de equipamiento.";
                    }
                }
                else
                {
                    Mensaje = "Debe cargar un depósito.";
                }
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
                cantidad = Request.Form["cantidad"].ToString();
                codigo = Request.Form["codigo"].ToString();
                observaciones = Request.Form["observaciones"].ToString();
                estado = Request.Form["estado"].ToString();
                idDeposito = Request.Form["idDeposito"].ToString();
                idTipoEquipamiento = Request.Form["idTipoEquipamiento"].ToString();
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("Debe ingresar un ID numérico válido.");
                }
                id = int.Parse(Request.Form["id"]);
                CargarDatos();

                if (Request.Form["codigo"] == "")
                {
                    throw new Exception("Debe ingresar código.");
                }

                if (Request.Form["estado"] == "")
                {
                    throw new Exception("Debe ingresar estado.");
                }

                if (Request.Form["idDeposito"] == "")
                {
                    throw new Exception("Debe ingresar depósito.");
                }
                if (!int.TryParse(Request.Form["idDeposito"], out _))
                {
                    throw new Exception("El campo depósito debe ser un numero valido.");
                }
                if (int.Parse(Request.Form["idDeposito"]) <= 0)
                {
                    throw new Exception("El campo depósito debe ser mayor que cero.");
                }
                if (Request.Form["idTipoEquipamiento"] == "")
                {
                    throw new Exception("Debe ingresar tipo de equipamiento.");
                }
                if (!int.TryParse(Request.Form["idTipoEquipamiento"], out _))
                {
                    throw new Exception("El campo tipo de equipamiento debe ser un numero valido.");
                }
                if (int.Parse(Request.Form["idTipoEquipamiento"]) <= 0)
                {
                    throw new Exception("El campo tipo de equipamiento debe ser mayor que cero.");
                }
                if (!int.TryParse(Request.Form["cantidad"], out _))
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }
                if (int.Parse(Request.Form["cantidad"]) <= 0)
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }

                Controladora unaControladora = new Controladora();
                Deposito unDeposito = unaControladora.BuscarDeposito(int.Parse(Request.Form["idDeposito"]));
                if (unDeposito == null)
                {
                    throw new Exception("Debe seleccionar un depósito existente.");
                }
                TipoEquipamiento unTipoEquipamiento = unaControladora.BuscarTipoEquipamiento(int.Parse(Request.Form["idTipoEquipamiento"]));
                if (unTipoEquipamiento == null)
                {
                    throw new Exception("Debe seleccionar un tipo de equipamiento existente.");
                }
                Equipamiento unRegistro = new Equipamiento(int.Parse(Request.Form["id"]), Request.Form["codigo"].ToString(), Request.Form["estado"].ToString(), unDeposito, unTipoEquipamiento, Request.Form["observaciones"].ToString(), int.Parse(Request.Form["cantidad"]));
                if (!unaControladora.AltaEquipamiento(unRegistro))
                {
                    throw new Exception("Ya existe un registro con ese ID.");
                }
                return Redirect("/PageEquipamiento/Listar");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
