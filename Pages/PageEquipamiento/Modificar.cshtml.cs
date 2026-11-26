using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEquipamiento
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        [BindProperty] public string id { get; set; } = "";
        [BindProperty] public string codigo { get; set; } = "";
        [BindProperty] public string estado { get; set; } = "";
        [BindProperty] public string idDeposito { get; set; } = "";
        [BindProperty] public string idTipoEquipamiento { get; set; } = "";
        [BindProperty] public string observaciones { get; set; } = "";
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
            try
            {
                CargarDatos();
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEquipamiento(id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                this.id = registro.Id.ToString();
                codigo = registro.Codigo;
                estado = registro.Estado;
                idDeposito = registro.Deposito.Id.ToString();
                idTipoEquipamiento = registro.TipoEquipamiento.Id.ToString();
                observaciones = registro.Observaciones;
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                registro = null;
            }
        }
        public IActionResult OnPostModificar()
        {
            try
            {
                CargarDatos();
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar id.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El campo id debe ser un numero valido.");
                }
                if (int.Parse(Request.Form["id"]) <= 0)
                {
                    throw new Exception("El campo id debe ser mayor que cero.");
                }
                if (Request.Form["codigo"] == "")
                {
                    throw new Exception("Debe ingresar código.");
                }
                if (Request.Form["codigo"].ToString().Length > 100)
                {
                    throw new Exception("El campo código admite hasta 100 caracteres.");
                }
                if (Request.Form["estado"] == "")
                {
                    throw new Exception("Debe ingresar estado.");
                }
                if (Request.Form["estado"].ToString().Length > 50)
                {
                    throw new Exception("El campo estado admite hasta 50 caracteres.");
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
                if (Request.Form["observaciones"].ToString().Length > 1000)
                {
                    throw new Exception("El campo observaciones admite hasta 1000 caracteres.");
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
                if (!unaControladora.ModificarEquipamiento(int.Parse(Request.Form["id"]), Request.Form["codigo"].ToString(), Request.Form["estado"].ToString(), unDeposito, unTipoEquipamiento, Request.Form["observaciones"].ToString()))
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
