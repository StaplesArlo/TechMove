﻿using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Interfaces
{
    public interface IServiceRequestService
    {
        Task<List<ServiceRequestDto>> GetAllServiceRequestsAsync(
            string? searchString = null,
            string? sortOrder = null,
            RequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        Task<ServiceRequestDto?> GetServiceRequestByIdAsync(int serviceRequestId);
        Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestDto dto);
        Task<ServiceRequestDto> UpdateServiceRequestAsync(int serviceRequestId, UpdateServiceRequestDto dto);
        Task<ServiceRequestDto> UpdateServiceRequestStatusAsync(int serviceRequestId, RequestStatus status);
        Task<bool> CancelServiceRequestAsync(int serviceRequestId);
        Task<bool> DeleteServiceRequestAsync(int serviceRequestId);
        Task<List<ServiceRequestDto>> GetServiceRequestsByContractAsync(int contractId);
        Task<decimal> GetTotalServiceRequestCostAsync(int contractId);
        Task<int> GetServiceRequestCountByStatusAsync(RequestStatus status);
    }
}