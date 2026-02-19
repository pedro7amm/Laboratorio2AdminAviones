
using Laboratorio2AdminAviones.Model;

namespace Laboratorio2AdminAviones.BL
{
    public class AdministradorAviones : IAdministradorAviones
    {
        private readonly IAvionRepository _avionRepository;

        public AdministradorAviones(IAvionRepository avionRepository)
        {
            _avionRepository = avionRepository;
        }

        public async Task ActivarAsync(int id)
        {
            await _avionRepository.ActivarAsync(id);
        }

        public async Task DesActivarAsync(int id)
        {
            await _avionRepository.DesActivarAsync(id);
        }

        public async Task AgregarAsync(Avion avion)
        {
            avion.Estado = Estado.Activo;
            await _avionRepository.AgregarAsync(avion);
        }

        public async Task<IEnumerable<Avion>> ObtenerAsync()
        {
            return await _avionRepository.ObtenerAsync();
        }

        public async Task<IEnumerable<Avion>> ObtenerActivosAsync()
        {
            return await _avionRepository.ObtenerActivosAsync();
        }

        public async Task<IEnumerable<Avion>> ObtenerInactivosAsync()
        {
            return await _avionRepository.ObtenerInactivosAsync();
        }

        public async Task<Avion?> ObtenerPorIdAsync(int id)
        {
            return await _avionRepository.ObtenerPorIdAsync(id);
        }

        public async Task EditarAsync(Avion avion)
        {
            var avionAModificar = await _avionRepository.ObtenerPorIdAsync(avion.Id);
            if (avionAModificar != null)
            {
                avionAModificar.Nombre = avion.Nombre;
                avionAModificar.Modelo = avion.Modelo;
                await _avionRepository.ActualizarAsync(avionAModificar);
            }
        }
    }
}
