using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Interfaces
{
    public interface IContractService
    {
        // Get contracts
        Task<List<ContractDto>> GetContractsAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            ContractStatus? status = null,
            string? searchString = null,
            string? sortOrder = null,
            ServiceLevel? serviceLevel = null,
            int? clientId = null);

        Task<ContractDto?> GetContractByIdAsync(int contractId);

        // Create contract (Admin only)
        Task<ContractDto> CreateContractAsync(CreateContractDto dto);

        // Sign contract (Client only)
        Task<ContractDto> UploadSignedContractAsync(int contractId, IFormFile file);

        // Download contract
        Task<byte[]> DownloadAgreementAsync(int contractId);

        // Helper methods
        Task<List<ContractDto>> GetContractsByClientAsync(int clientId);
        Task<bool> CanCreateServiceRequestAsync(int contractId);
        Task<List<ContractDto>> GetExpiringContractsAsync(int daysThreshold = 30);
        Task<int> AutoUpdateExpiredContractsAsync();
    }
}