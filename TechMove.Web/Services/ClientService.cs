using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using System.Text.Json;
using TechMove.Shared.Dtos;
using TechMove.Shared.Helpers;
using TechMove.Web.Interfaces;

namespace TechMove.Web.Services
{
    public class ClientService : IClientService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<List<ClientDto>> GetClientsAsync(string? searchString = null, string? sortOrder = null)
        {
            var query = QueryHelper.BuildQueryString(("searchString", searchString), ("sortOrder", sortOrder));
            var response = await _httpClient.GetAsync($"api/client{query}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ClientDto>>(json, _jsonOptions) ?? new List<ClientDto>();
        }

        public async Task<ClientDto?> GetClientByIdAsync(int clientId)
        {
            var response = await _httpClient.GetAsync($"api/client/{clientId}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClientDto>(json, _jsonOptions);
        }

        public async Task<ClientDto> CreateClientAsync(CreateClientDto client)
        {
            var content = new StringContent(JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/client", content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClientDto>(json, _jsonOptions)!;
        }

        public async Task<ClientDto> UpdateClientAsync(int clientId, UpdateClientDto client)
        {
            var content = new StringContent(JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/client/{clientId}", content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ClientDto>(json, _jsonOptions)!;
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            var response = await _httpClient.DeleteAsync($"api/client/{clientId}");
            return response.IsSuccessStatusCode;
        }
    }
}
