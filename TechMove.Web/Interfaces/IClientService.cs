using TechMove.Shared.Dtos;

namespace TechMove.Web.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientDto>> GetClientsAsync(string? searchString = null, string? sortOrder = null);
        Task<ClientDto?> GetClientByIdAsync(int clientId);
        Task<ClientDto> CreateClientAsync(CreateClientDto client);
        Task<ClientDto> UpdateClientAsync(int clientId, UpdateClientDto client);
        Task<bool> DeleteClientAsync(int clientId);
    }
}
