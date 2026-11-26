using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageDeposito
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        [BindProperty] public string id { get; set; } = "";
        [BindProperty] public string nombre { get; set; } = "";
        [BindProperty] public string direccion { get; set; } = "";
        [BindProperty] public string descripcion { get; set; } = "";
        public Deposito registro { get; set; } = new Deposito();
        public void OnGet()
        {
            try
            {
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
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar nombre.");
                }
                if (Request.Form["nombre"].ToString().Length > 100)
                {
                    throw new Exception("El campo nombre admite hasta 100 caracteres.");
                }
                if (Request.Form["direccion"] == "")
                {
                    throw new Exception("Debe ingresar dirección.");
                }
                if (Request.Form["direccion"].ToString().Length > 200)
                {
                    throw new Exception("El campo dirección admite hasta 200 caracteres.");
                }
                if (Request.Form["descripcion"].ToString().Length > 500)
                {
                    throw new Exception("El campo descripción admite hasta 500 caracteres.");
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
