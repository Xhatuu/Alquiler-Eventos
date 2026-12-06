using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageCliente
{
    public class AltaModel : PageModel
    {
        public int id { get; set; } = 0;
        public string nombre { get; set; } = "";
        public string tipo { get; set; } = "";
        public string documento { get; set; } = "";
        public string direccion { get; set; } = "";
        public string telefono { get; set; } = "";
        public string email { get; set; } = "";
        public bool activo { get; set; } = true; 
        public string Mensaje { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdCliente();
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
                tipo = Request.Form["tipo"].ToString();
                documento = Request.Form["documento"].ToString();
                direccion = Request.Form["direccion"].ToString();
                telefono = Request.Form["telefono"].ToString();
                email = Request.Form["email"].ToString();
                activo = false;
                if (Request.Form["activo"] == "true")
                {
                    activo = true;
                }
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID del Cliente");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("El ID del Cliente debe ser un numero");
                }

                id = int.Parse(Request.Form["id"]);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar el Nombre del Cliente");
                }
                if (Request.Form["tipo"] == "")
                {
                    throw new Exception("Debe ingresar el Tipo del Cliente");
                }
                if (Request.Form["documento"] == "")
                {
                    throw new Exception("Debe ingresar el Documento del Cliente");
                }
                if (Request.Form["direccion"] == "")
                {
                    throw new Exception("Debe ingresar la Dirección del Cliente");
                }
                if (Request.Form["telefono"] == "")
                {
                    throw new Exception("Debe ingresar el Teléfono del Cliente");
                }
                if (Request.Form["email"] == "")
                {
                    throw new Exception("Debe ingresar el Email del Cliente");
                }

                int Id = int.Parse(Request.Form["id"]);
                string Nombre = Request.Form["nombre"];
                string Tipo = Request.Form["tipo"];
                string Documento = Request.Form["documento"];
                string Direccion = Request.Form["direccion"];
                string Telefono = Request.Form["telefono"];
                string Email = Request.Form["email"];
                bool Activo = activo;

                Cliente unCliente = new Cliente(Id, Nombre, Tipo, Documento, Direccion, Telefono, Email, Activo);

                Controladora unaControladora = new Controladora();

                if (!unaControladora.AltaCliente(unCliente))
                {
                    throw new Exception("Ya existe un Cliente con ese ID");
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
