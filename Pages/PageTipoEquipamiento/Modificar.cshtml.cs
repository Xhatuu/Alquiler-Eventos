using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageTipoEquipamiento
{
    public class ModificarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public TipoEquipamiento registro { get; set; } = new TipoEquipamiento();
        public void OnGet(int id)
        {
            Controladora unaControladora = new Controladora();
            registro = unaControladora.BuscarTipoEquipamiento(id);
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
                registro = unaControladora.BuscarTipoEquipamiento(Id);
                if (registro == null)
                {
                    throw new Exception("El registro no existe.");
                }
                if (!int.TryParse(Request.Form["cantidadDisponible"], out _))
                {
                    throw new Exception("La cantidad total debe ser un número entero.");
                }
                if (!double.TryParse(Request.Form["precioAlquiler"], out _))
                {
                    throw new Exception("El precio debe ser un número válido.");
                }
                string Nombre = Request.Form["nombre"];
                string Descripcion = Request.Form["descripcion"];
                string Caracteristicas = Request.Form["caracteristicas"];
                int Cantidad = int.Parse(Request.Form["cantidadDisponible"]);
                double Precio = double.Parse(Request.Form["precioAlquiler"]);
                bool Individualizado = false;
                if (Request.Form["individualizado"] == "true")
                {
                    Individualizado = true;
                }
                registro = new TipoEquipamiento(Id, Nombre, Descripcion, Caracteristicas, Individualizado, Cantidad, Precio);
                if (Request.Form["nombre"] == "")
                {
                    throw new Exception("Debe ingresar nombre del tipo.");
                }
                if (!unaControladora.ModificarTipoEquipamiento(Id, Nombre, Descripcion, Caracteristicas, Individualizado, Cantidad, Precio))
                {
                    throw new Exception("El tipo de equipamiento no existe.");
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
