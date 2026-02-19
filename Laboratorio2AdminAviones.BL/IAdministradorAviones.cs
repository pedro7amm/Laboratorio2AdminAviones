using Laboratorio2AdminAviones.Model;

namespace Laboratorio2AdminAviones.BL
{
    public interface IAdministradorAviones
    {
        Task ActivarAsync(int id);
        Task DesActivarAsync(int id);

        Task AgregarAsync(Avion avion);
        Task EditarAsync(Avion avion);

        Task<IEnumerable<Avion>> ObtenerAsync();
        Task<IEnumerable<Avion>> ObtenerActivosAsync();
        Task<IEnumerable<Avion>> ObtenerInactivosAsync();

        Task<Avion?> ObtenerPorIdAsync(int id);
    }
}
