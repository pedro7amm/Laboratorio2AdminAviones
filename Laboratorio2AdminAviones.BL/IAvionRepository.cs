using Laboratorio2AdminAviones.Model;

namespace Laboratorio2AdminAviones.BL
{
    public interface IAvionRepository
    {
        Task<Avion?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Avion>> ObtenerAsync();
        Task<IEnumerable<Avion>> ObtenerActivosAsync();
        Task<IEnumerable<Avion>> ObtenerInactivosAsync();

        Task AgregarAsync(Avion avion);
        Task ActualizarAsync(Avion avion);
        Task EliminarAsync(int id);

        Task ActivarAsync(int id);
        Task DesActivarAsync(int id);
    }
}
