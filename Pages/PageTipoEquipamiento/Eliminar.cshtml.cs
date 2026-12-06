using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageTipoEquipamiento
{
    public class EliminarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public TipoEquipamiento registro { get; set; } = new TipoEquipamiento();
        public void OnGet(int id)
        {
            try
            {
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarTipoEquipamiento(id);
                if (registro == null)
                {
                    throw new Exception("El tipo de equipamiento no existe.");
                }
            }
            catch (Exception Error)
            {
                registro = null;
                Mensaje = Error.Message;
            }
        }
        public IActionResult OnPostEliminar()
        {
            try
            {
                if (Request.Form["id"] == "")
                {
                    throw new Exception("Debe ingresar el ID.");
                }
                if (!int.TryParse(Request.Form["id"], out _))
                {
                    throw new Exception("Debe seleccionar un tipo válido.");
                }
                int Id = int.Parse(Request.Form["id"]);
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarTipoEquipamiento(Id);
                if (!unaControladora.BajaTipoEquipamiento(Id))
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
