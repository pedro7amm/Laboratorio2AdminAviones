using Microsoft.AspNetCore.Mvc;

namespace Laboratorio2AdminAviones.UI.Controllers
{
    public class GestionDeAvionesActivosController : Controller
    {
        private readonly ServicioApi _servicioApi;

        public GestionDeAvionesActivosController(ServicioApi servicioApi)
        {
            _servicioApi = servicioApi;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _servicioApi.ObtenerAvionesActivosAsync();
            return View(lista);
        }
    }
}
