using Microsoft.AspNetCore.Mvc;
using TechMove.API.Interfaces;
using TechMove.Shared.Dtos;

namespace TechMove.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController(IClientService clientService, ILogger<ClientController> logger) : ApiControllerBase
    {
        private readonly IClientService _clientService = clientService;
        private readonly ILogger<ClientController> _logger = logger;

        [HttpGet()]
        public Task<IActionResult> GetClients([FromQuery] string? searchString, [FromQuery] string? sortOrder) =>
            HandleRequest(() => _clientService.GetAllClientsAsync(searchString, sortOrder), _logger, "Error retrieving clients");

        [HttpGet("{clientId}")]
        public Task<IActionResult> GetClient(int clientId) =>
            HandleRequest(() => _clientService.GetClientByIdAsync(clientId), _logger, $"Error retrieving client #{clientId}");

        [HttpGet("by-email/{email}")]
        public Task<IActionResult> GetClientByEmail(string email) =>
            HandleRequest(() => _clientService.GetClientByEmailAsync(email), _logger, $"Error retrieving client by email {email}");

        [HttpPost()]
        public async Task<IActionResult> NewClient([FromBody] CreateClientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)) });

            return await HandleRequest(() => _clientService.CreateClientAsync(dto), _logger, "Error creating client");
        }

        [HttpPut("{clientId}")]
        public Task<IActionResult> UpdateClient(int clientId, [FromBody] UpdateClientDto dto) =>
            HandleRequest(() => _clientService.UpdateClientAsync(clientId, dto), _logger, $"Error updating client #{clientId}");

        [HttpDelete("{clientId}")]
        public Task<IActionResult> DeleteClient(int clientId) =>
            HandleRequest(() => _clientService.DeleteClientAsync(clientId), _logger, $"Error deleting client #{clientId}");

        [HttpGet("{clientId}/exists")]
        public Task<IActionResult> ClientExists(int clientId) =>
            HandleRequest(() => _clientService.ClientExistsAsync(clientId), _logger, $"Error checking existence of client #{clientId}");

        [HttpGet("{clientId}/contract-count")]
        public Task<IActionResult> GetClientContractCount(int clientId) =>
            HandleRequest(() => _clientService.GetClientContractCountAsync(clientId), _logger, $"Error getting contract count for client #{clientId}");
    }
}