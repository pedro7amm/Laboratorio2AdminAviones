using Laboratorio2AdminAviones.Model;
using Newtonsoft.Json;
using System.Text;

namespace Laboratorio2AdminAviones.UI
{
    public class ServicioApi
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ServicioApi(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Avion>> ObtenerAvionesAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioAviones/Obtener");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<List<Avion>> ObtenerAvionesActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioAviones/ObtenerActivos");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<List<Avion>> ObtenerAvionesInActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync("api/ServicioAviones/ObtenerInactivos");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Avion>>(result) ?? [];
        }

        public async Task<Avion?> ObtenerAvionPorIdAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.GetAsync($"api/ServicioAviones/ObtenerPorId?id={id}");

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Avion>(result);
        }

        public async Task AgregarAvionAsync(Avion avion)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var json = JsonConvert.SerializeObject(avion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/ServicioAviones/Agregar", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task EditarAvionAsync(Avion avion)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var json = JsonConvert.SerializeObject(avion);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/ServicioAviones/Editar", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task ActivarAvionAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.PutAsync($"api/ServicioAviones/Activar?id={id}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task DesactivarAvionAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("AvionesApi");
            var response = await client.PutAsync($"api/ServicioAviones/DesActivar?id={id}", null);
            response.EnsureSuccessStatusCode();
        }

    }
}
