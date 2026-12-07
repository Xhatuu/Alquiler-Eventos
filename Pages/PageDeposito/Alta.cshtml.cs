using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageDeposito
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public int id { get; set; } = 0;
        public string nombre { get; set; } = "";
        public string direccion { get; set; } = "";
        public string descripcion { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdDeposito();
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
                nombre = Request.Form["nombre"].ToString();
                direccion = Request.Form["direccion"].ToString();
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar id.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El campo id debe ser un numero valido.");
                }

                id = int.Parse(Request.Form["id"]);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar nombre.");
                }

                if (Request.Form["direccion"] == "")
                {
                    throw new Exception("Debe ingresar dirección.");
                }

                Controladora unaControladora = new Controladora();
                Deposito unRegistro = new Deposito(int.Parse(Request.Form["id"]), Request.Form["nombre"].ToString(), Request.Form["direccion"].ToString(), Request.Form["descripcion"].ToString());
                if (!unaControladora.AltaDeposito(unRegistro))
                {
                    throw new Exception("Ya existe un registro con ese ID.");
                }
                return Redirect("/PageDeposito/Listar");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
