using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageTipoEquipamiento
{
    public class AltaModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public int id { get; set; }
        public string nombre { get; set; } = "";
        public string descripcion { get; set; } = "";
        public string caracteristicas { get; set; } = "";
        public bool individualizado { get; set; }
        public string cantidadDisponible { get; set; } = "0";
        public string precioAlquiler { get; set; } = "";
        public void OnGet()
        {
            try
            {
                Controladora unaControladora = new Controladora();
                id = unaControladora.ProximoIdTipoEquipamiento();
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
                nombre = Request.Form["nombre"];
                descripcion = Request.Form["descripcion"];
                caracteristicas = Request.Form["caracteristicas"];
                individualizado = Request.Form["individualizado"] == "true";
                cantidadDisponible = Request.Form["cantidadDisponible"];
                precioAlquiler = Request.Form["precioAlquiler"];
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("Debe ingresar un ID válido.");
                }
                id = int.Parse(Request.Form["id"]);
                if (!int.TryParse(Request.Form["cantidadDisponible"], out _))
                {
                    throw new Exception("La cantidad total debe ser un número entero.");
                }
                if (!double.TryParse(Request.Form["precioAlquiler"], out _))
                {
                    throw new Exception("El precio debe ser un número válido.");
                }
                int Cantidad = int.Parse(Request.Form["cantidadDisponible"]);
                double Precio = double.Parse(Request.Form["precioAlquiler"]);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar nombre del tipo.");
                }



                Controladora unaControladora = new Controladora();
                TipoEquipamiento unTipo = new TipoEquipamiento(id, nombre, descripcion, caracteristicas, individualizado, Cantidad, Precio);
                if (!unaControladora.AltaTipoEquipamiento(unTipo))
                {
                    throw new Exception("Ya existe un tipo de equipamiento con ese ID.");
                }
                return Redirect("/PageTipoEquipamiento/Listar");
            }
            catch (Exception Error)
            {
                Mensaje = Error.Message;
                return Page();
            }
        }
    }
}
