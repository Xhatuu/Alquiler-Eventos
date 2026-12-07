using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageDeposito
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public Deposito registro { get; set; } = new Deposito();
        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            registro = unaControladora.BuscarDeposito(id);
        }
        public IActionResult OnPostModificar()
        {
            try
            {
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
                registro = unaControladora.BuscarDeposito(Id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                string Nombre = Request.Form["nombre"];
                string Direccion = Request.Form["direccion"];
                string Descripcion = Request.Form["descripcion"];
                registro = new Deposito(Id, Nombre, Direccion, Descripcion);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar nombre.");
                }
                if (Request.Form["direccion"] == "")
                {
                    throw new Exception("Debe ingresar dirección.");
                }
                if (!unaControladora.ModificarDeposito(Id, Nombre, Direccion, Descripcion))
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
