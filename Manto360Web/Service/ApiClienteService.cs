using Manto360Web.Models;
using Manto360Web.Models.DTO;
using System.Net.Http.Json; 

namespace Manto360Web.Service
{
    public class ApiClienteService
    {
        private readonly HttpClient _httpClient;

        public ApiClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // 1. OBTENER TÉCNICOS (Llama a GET /api/usuarios/tecnicos)
        public async Task<List<Usuario>?> GetTecnicosAsync()
        {
            try
            {
                // La URL se resuelve como: [BaseAddress]/usuarios/tecnicos
                var response = await _httpClient.GetAsync("usuarios/tecnicos");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Usuario>>();
            }
            catch (HttpRequestException ex)
            {
                // Aquí puedes loggear el error (ej: la API no está corriendo)
                Console.WriteLine($"Error al obtener técnicos: {ex.Message}");
                return new List<Usuario>(); // Devuelve lista vacía para no romper el programa
            }
        }

        // 2. OBTENER CLIENTES (Llama a GET /api/clientes)
        public async Task<List<Cliente>?> GetClientesAsync()
        {
            try
            {
                // La URL se resuelve como: [BaseAddress]/clientes
                var response = await _httpClient.GetAsync("clientes");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Cliente>>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al obtener clientes: {ex.Message}");
                return new List<Cliente>();
            }
        }

        // 3. CREAR ORDEN (Llama a POST /api/ordenes)
        public async Task<bool> CrearOrdenAsync(OrdenTrabajo orden)
        {
            try
            {
                // Envía el objeto 'orden' serializado como JSON al endpoint
                var response = await _httpClient.PostAsJsonAsync("ordenes", orden);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al crear orden: {ex.Message}");
                return false;
            }
        }
    }
}