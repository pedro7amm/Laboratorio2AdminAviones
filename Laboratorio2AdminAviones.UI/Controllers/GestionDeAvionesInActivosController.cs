using Microsoft.AspNetCore.Mvc;

namespace Laboratorio2AdminAviones.UI.Controllers
{
    public class GestionDeAvionesInActivosController : Controller
    {
        private readonly ServicioApi _servicioApi;

        public GestionDeAvionesInActivosController(ServicioApi servicioApi)
        {
            _servicioApi = servicioApi;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _servicioApi.ObtenerAvionesInActivosAsync();
            return View(lista);
        }
    }
}
