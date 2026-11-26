using Microsoft.EntityFrameworkCore;
using TechMove.API.Data;
using TechMove.API.Interfaces;
using TechMove.API.Models;
using TechMove.Shared.Dtos;
using TechMove.Shared.Helpers;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Services
{
    public class ClientService : IClientService
    {
        private readonly DBContext _context;
        private readonly ILogger<ClientService> _logger;

        public ClientService(DBContext context, ILogger<ClientService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ClientDto>> GetAllClientsAsync(string? searchString = null, string? sortOrder = null)
        {
            var query = _context.Clients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c =>
                    c.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    c.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    c.Region.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            var clients = await query.ToListAsync();

            var customSorts = new Dictionary<string, Func<Client, object>>
            {
                ["name"] = c => c.Name,
                ["email"] = c => c.Email,
                ["region"] = c => c.Region,
                ["createdAt"] = c => c.CreatedAt,
                ["id"] = c => c.ClientID
            };

            clients = SortHelpers.ApplySorting(clients, sortOrder, c => c.Name, customSorts).ToList();

            return clients.Select(c => new ClientDto
            {
                ClientID = c.ClientID,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Region = c.Region,
                CreatedAt = c.CreatedAt
            }).ToList();
        }

        public async Task<ClientDto?> GetClientByIdAsync(int clientId)
        {
            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClientID == clientId);

            if (client == null) return null;

            return new ClientDto
            {
                ClientID = client.ClientID,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Region = client.Region,
                CreatedAt = client.CreatedAt
            };
        }

        public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Client name is required");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required");

            // Check for duplicate email
            if (await EmailExistsAsync(dto.Email))
                throw new InvalidOperationException($"Client with email {dto.Email} already exists");

            var client = new Client
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone ?? string.Empty,
                Region = dto.Region ?? string.Empty,
                CreatedAt = DateTime.Now
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created new client: {ClientName} (ID: {ClientID})", client.Name, client.ClientID);

            return new ClientDto
            {
                ClientID = client.ClientID,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Region = client.Region,
                CreatedAt = client.CreatedAt
            };
        }
        public async Task<ClientDto> UpdateClientAsync(int clientId, UpdateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(clientId);
            if (client == null)
                throw new KeyNotFoundException($"Client with ID {clientId} not found");

            if (!string.IsNullOrWhiteSpace(dto.Name))
                client.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (dto.Email != client.Email && await EmailExistsAsync(dto.Email))
                    throw new InvalidOperationException($"Email {dto.Email} is already in use");
                client.Email = dto.Email;
            }

            if (dto.Phone != null)
                client.Phone = dto.Phone;

            if (dto.Region != null)
                client.Region = dto.Region;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated client: {ClientName} (ID: {ClientID})", client.Name, client.ClientID);

            return new ClientDto
            {
                ClientID = client.ClientID,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Region = client.Region,
                CreatedAt = client.CreatedAt
            };
        }
        public async Task<bool> DeleteClientAsync(int clientId)
        {
            var client = await _context.Clients
                .Include(c => c.Contracts)
                .FirstOrDefaultAsync(c => c.ClientID == clientId);

            if (client == null) return false;

            if (client.Contracts.Any(c => c.Status != ContractStatus.Expired))
                throw new InvalidOperationException("Cannot delete client with active contracts");

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted client: {ClientName} (ID: {ClientID})", client.Name, client.ClientID);
            return true;
        }
        public async Task<bool> ClientExistsAsync(int clientId)
        {
            return await _context.Clients.AnyAsync(c => c.ClientID == clientId);
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Clients.AnyAsync(c => c.Email == email);
        }
        public async Task<ClientDto?> GetClientByEmailAsync(string email)
        {
            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Email == email);

            if (client == null) return null;

            return new ClientDto
            {
                ClientID = client.ClientID,
                Name = client.Name,
                Email = client.Email,
                Phone = client.Phone,
                Region = client.Region,
                CreatedAt = client.CreatedAt
            };
        }
        public async Task<int> GetClientContractCountAsync(int clientId)
        {
            return await _context.Contracts.CountAsync(c => c.ClientID == clientId);
        }
    }
}