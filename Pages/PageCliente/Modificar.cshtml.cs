using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageCliente
{
    public class ModificarModel : PageModel
    {
        public Cliente cliente { get; set; } = new Cliente();
        public string Mensaje { get; set; } = "";
        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            cliente = unaControladora.BuscarCliente(id);
        }
        public IActionResult OnPostModificar()
        {
            try
            {
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID del Cliente");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El ID del Cliente debe ser un numero");
                }

                int Id = int.Parse(Request.Form["id"]);
                string Nombre = Request.Form["nombre"];
                string Tipo = Request.Form["tipo"];
                string Documento = Request.Form["documento"];
                string Direccion = Request.Form["direccion"];
                string Telefono = Request.Form["telefono"];
                string Email = Request.Form["email"];
                bool Activo = false;
                if (Request.Form["activo"] == "true")
                {
                    Activo = true;
                }
                cliente = new Cliente(Id, Nombre, Tipo, Documento, Direccion, Telefono, Email, Activo);

                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar el Nombre del Cliente");
                }
                if (Request.Form["tipo"] == "")
                {
                    throw new Exception("Debe ingresar el tipo del Cliente");
                }
                if (Request.Form["documento"] == "")
                {
                    throw new Exception("Debe ingresar el documento del Cliente");
                }
                if (Request.Form["direccion"] == "")
                {
                    throw new Exception("Debe ingresar Dirección del Cliente");
                }
                if (Request.Form["telefono"] == "")
                {
                    throw new Exception("Debe ingresar el Teléfono del Cliente");
                }
                if (Request.Form["email"] == "")
                {
                    throw new Exception("Debe ingresar el Email del Cliente");
                }



                Controladora unaControladora = new Controladora();

                if (!unaControladora.ModificarCliente(Id, Nombre, Tipo, Documento, Direccion, Telefono, Email, Activo))
                {
                    throw new Exception("El Cliente no existe");
                }
                return Redirect("/PageCliente/Listar");

            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
