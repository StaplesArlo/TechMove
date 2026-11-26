using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Interfaces;

public interface IContractService
{
    Task<List<ContractDto>> GetContractsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        ContractStatus? status = null,
        string? searchString = null,
        string? sortOrder = null,
        ServiceLevel? serviceLevel = null,
        int? clientId = null);

    Task<ContractDto?> GetContractByIdAsync(int contractId);
    Task<ContractDto> CreateContractAsync(CreateContractDto dto);
    Task<bool> UploadAgreementAsync(int contractId, IFormFile file);
    Task<bool> SignContractAsync(int contractId, IFormFile signedFile);
    Task<byte[]> DownloadContractAsync(int contractId);
    Task<bool> UpdateContractStatusAsync(int contractId, ContractStatus status);
    Task<bool> DeleteContractAsync(int contractId);
}