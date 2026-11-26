using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageDeposito
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        [BindProperty] public string id { get; set; } = "";
        [BindProperty] public string nombre { get; set; } = "";
        [BindProperty] public string direccion { get; set; } = "";
        [BindProperty] public string descripcion { get; set; } = "";
        public Deposito registro { get; set; } = new Deposito();
        public void OnGet(int id)
        {
            try
            {
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarDeposito(id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                this.id = registro.Id.ToString();
                nombre = registro.Nombre;
                direccion = registro.Direccion;
                descripcion = registro.Descripcion;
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
                if (!unaControladora.ModificarDeposito(int.Parse(Request.Form["id"]), Request.Form["nombre"].ToString(), Request.Form["direccion"].ToString(), Request.Form["descripcion"].ToString()))
                {
                    throw new Exception("El registro no existe o los datos seleccionados no son validos.");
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
