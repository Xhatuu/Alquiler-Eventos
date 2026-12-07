using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEquipamiento
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public Equipamiento registro { get; set; } = new Equipamiento();
        public List<Deposito> Depositos { get; set; } = new List<Deposito>();
        public List<TipoEquipamiento> TiposEquipamiento { get; set; } = new List<TipoEquipamiento>();
        private void CargarDatos()
        {
            Controladora unaControladora = new Controladora();
            Depositos = unaControladora.ListarDepositos();
            TiposEquipamiento = unaControladora.ListarTiposEquipamiento();
        }
        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            registro = unaControladora.BuscarEquipamiento(id);
            CargarDatos();
        }
        public IActionResult OnPostModificar()
        {
            try
            {
                CargarDatos();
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
                registro = unaControladora.BuscarEquipamiento(Id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                if (Request.Form["idDeposito"] == "")
                {
                    throw new Exception("Debe ingresar depósito.");
                }
                if (!int.TryParse(Request.Form["idDeposito"], out _))
                {
                    throw new Exception("El campo depósito debe ser un numero valido.");
                }
                if (Request.Form["idTipoEquipamiento"] == "")
                {
                    throw new Exception("Debe ingresar tipo de equipamiento.");
                }
                if (!int.TryParse(Request.Form["idTipoEquipamiento"], out _))
                {
                    throw new Exception("El campo tipo de equipamiento debe ser un numero valido.");
                }
                if (!int.TryParse(Request.Form["cantidad"], out _))
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }
                string Codigo = Request.Form["codigo"];
                string Estado = Request.Form["estado"];
                int Cantidad = int.Parse(Request.Form["cantidad"]);
                string Observaciones = Request.Form["observaciones"];
                Deposito unDeposito = unaControladora.BuscarDeposito(int.Parse(Request.Form["idDeposito"]));
                TipoEquipamiento unTipo = unaControladora.BuscarTipoEquipamiento(int.Parse(Request.Form["idTipoEquipamiento"]));
                if (unDeposito == null)
                {
                    throw new Exception("Debe seleccionar un depósito existente.");
                }
                if (unTipo == null)
                {
                    throw new Exception("Debe seleccionar un tipo de equipamiento existente.");
                }
                registro = new Equipamiento(Id, Codigo, Estado, unDeposito, unTipo, Observaciones, Cantidad);
                if (Request.Form["codigo"] == "")
                {
                    throw new Exception("Debe ingresar código.");
                }
                if (Request.Form["estado"] == "")
                {
                    throw new Exception("Debe ingresar estado.");
                }
                if (Cantidad <= 0)
                {
                    throw new Exception("Debe ingresar una cantidad mayor que cero.");
                }
                if (!unaControladora.ModificarEquipamiento(Id, Codigo, Estado, unDeposito, unTipo, Observaciones, Cantidad))
                {
                    throw new Exception("El registro no existe o los datos seleccionados no son validos.");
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
