using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Interfaces
{
    public interface IServiceRequestService
    {
        Task<List<ServiceRequestDto>> GetServiceRequestsAsync(
            string? searchString = null,
            string? sortOrder = null,
            RequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        Task<ServiceRequestDto?> GetServiceRequestByIdAsync(int serviceRequestId);

        Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestDto request);

        Task<ServiceRequestDto> UpdateServiceRequestAsync(int serviceRequestId, UpdateServiceRequestDto request);

        Task<bool> UpdateServiceRequestStatusAsync(int serviceRequestId, RequestStatus status);

        Task<bool> CancelServiceRequestAsync(int serviceRequestId);

        Task<bool> DeleteServiceRequestAsync(int serviceRequestId);

        Task<decimal> GetTotalServiceRequestCostAsync(int contractId);

        Task<int> GetServiceRequestCountByStatusAsync(RequestStatus status);

        Task<List<ServiceRequestDto>> GetServiceRequestsByContractAsync(int contractId);
    }
}