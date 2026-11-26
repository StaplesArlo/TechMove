using TechMove.Shared.Dtos;

namespace TechMove.API.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientDto>> GetAllClientsAsync(string? searchString = null, string? sortOrder = null);
        Task<ClientDto?> GetClientByIdAsync(int clientId);
        Task<ClientDto> CreateClientAsync(CreateClientDto dto);
        Task<ClientDto> UpdateClientAsync(int clientId, UpdateClientDto dto);
        Task<bool> DeleteClientAsync(int clientId);
        Task<bool> ClientExistsAsync(int clientId);
        Task<bool> EmailExistsAsync(string email);
        Task<ClientDto?> GetClientByEmailAsync(string email);
        Task<int> GetClientContractCountAsync(int clientId);
    }
}