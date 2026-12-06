using Alquiler_Eventos.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alquiler_Eventos.Pages.PageEquipamiento
{
    public class EliminarModel : PageModel
    {
        public string Mensaje { get; set; } = "";
        public Equipamiento registro { get; set; } = new Equipamiento();
        public void OnGet(int id)
        {
            try
            {
                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEquipamiento(id);
                if (registro == null)
                {
                    Mensaje = "El registro no existe.";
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
                    throw new Exception("Debe ingresar un ID numerico.");
                }
                int Id = int.Parse(Request.Form["id"]);

                Controladora unaControladora = new Controladora();
                registro = unaControladora.BuscarEquipamiento(Id);
                if (!unaControladora.BajaEquipamiento(Id))
                {
                    throw new Exception("El registro no existe.");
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
