using Laboratorio2AdminAviones.Model;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio2AdminAviones.UI.Controllers
{
    public class GestionDeAvionesController : Controller
    {
        private readonly ServicioApi _servicioApi;

        public GestionDeAvionesController(ServicioApi servicioApi)
        {
            _servicioApi = servicioApi;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var lista = await _servicioApi.ObtenerAvionesAsync();
            return View(lista);
        }

        // DETALLE
        public async Task<IActionResult> Details(int id)
        {
            var avion = await _servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }

        // CREAR
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Avion avion)
        {
            if (!ModelState.IsValid)
                return View(avion);

            await _servicioApi.AgregarAvionAsync(avion);
            return RedirectToAction(nameof(Index));
        }

        // EDITAR
        public async Task<IActionResult> Edit(int id)
        {
            var avion = await _servicioApi.ObtenerAvionPorIdAsync(id);
            return View(avion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Avion avion)
        {
            if (!ModelState.IsValid)
                return View(avion);

            await _servicioApi.EditarAvionAsync(avion);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Activar(int id)
        {
            await _servicioApi.ActivarAvionAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Desactivar(int id)
        {
            await _servicioApi.DesactivarAvionAsync(id);
            return RedirectToAction(nameof(Index));
        }


    }
}
