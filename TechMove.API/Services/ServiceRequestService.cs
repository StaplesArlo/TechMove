using Microsoft.EntityFrameworkCore;
using TechMove.API.Interfaces;
using TechMove.API.Data;
using TechMove.Shared.Helpers;
using static TechMove.Shared.EnumValues;
using TechMove.API.Models;
using TechMove.Shared.Dtos;

namespace TechMove.API.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly DBContext _context;
        private readonly IContractService _contractService;
        private readonly ILogger<ServiceRequestService> _logger;

        public ServiceRequestService(
            DBContext context,
            IContractService contractService,
            ILogger<ServiceRequestService> logger)
        {
            _context = context;
            _contractService = contractService;
            _logger = logger;
        }

        public async Task<List<ServiceRequestDto>> GetAllServiceRequestsAsync(
            string? searchString = null,
            string? sortOrder = null,
            RequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var query = _context.ServiceRequests
                .Include(r => r.Contract)
                .ThenInclude(c => c!.Client)
                .Include(r => r.Client)
                .AsNoTracking()
                .AsQueryable();

            // Status filter
            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            // Date range filters
            if (fromDate.HasValue)
                query = query.Where(r => r.RequestedDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(r => r.RequestedDate <= toDate.Value);

            var requests = await query.ToListAsync();

            // Search (in-memory)
            if (!string.IsNullOrEmpty(searchString))
            {
                requests = requests.Where(r =>
                    r.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    (r.Client?.Name?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    r.ReferenceNumber?.Contains(searchString, StringComparison.OrdinalIgnoreCase) == true ||
                    r.ContractID.ToString().Contains(searchString)).ToList();
            }

            // Apply sorting using SortHelper
            var customSorts = new Dictionary<string, Func<ServiceRequest, object>>
            {
                ["date"] = r => r.RequestedDate,
                ["requestedDate"] = r => r.RequestedDate,
                ["status"] = r => r.Status.ToString(),
                ["cost"] = r => r.Cost,
                ["contractId"] = r => r.ContractID,
                ["id"] = r => r.ServiceRequestID,
                ["referenceNumber"] = r => r.ReferenceNumber ?? ""
            };

            requests = SortHelpers.ApplySorting(requests, sortOrder, r => r.RequestedDate, customSorts).ToList();

            // Map to DTOs
            return requests.Select(r => new ServiceRequestDto
            {
                ServiceRequestID = r.ServiceRequestID,
                ContractID = r.ContractID,
                ClientID = r.ClientID,
                ClientName = r.Client?.Name ?? r.Contract?.Client?.Name ?? "Unknown",
                Description = r.Description,
                Cost = r.Cost,
                Status = r.Status,
                ReferenceNumber = r.ReferenceNumber ?? GenerateReferenceNumber(r.ServiceRequestID),
                RequestedDate = r.RequestedDate,
                CompletedDate = r.CompletedDate
            }).ToList();
        }

        public async Task<ServiceRequestDto?> GetServiceRequestByIdAsync(int serviceRequestId)
        {
            var request = await _context.ServiceRequests
                .Include(r => r.Contract)
                .ThenInclude(c => c!.Client)
                .Include(r => r.Client)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ServiceRequestID == serviceRequestId);

            if (request == null) return null;

            return new ServiceRequestDto
            {
                ServiceRequestID = request.ServiceRequestID,
                ContractID = request.ContractID,
                ClientID = request.ClientID,
                ClientName = request.Client?.Name ?? request.Contract?.Client?.Name ?? "Unknown",
                Description = request.Description,
                Cost = request.Cost,
                Status = request.Status,
                ReferenceNumber = request.ReferenceNumber ?? GenerateReferenceNumber(request.ServiceRequestID),
                RequestedDate = request.RequestedDate,
                CompletedDate = request.CompletedDate
            };
        }

        public async Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestDto dto)
        {
            // Validate contract is Active
            var canCreate = await _contractService.CanCreateServiceRequestAsync(dto.ContractID);
            if (!canCreate)
                throw new InvalidOperationException("Service requests can only be created for Active contracts");

            // Get the contract to get ClientID
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.ContractID == dto.ContractID);

            if (contract == null)
                throw new InvalidOperationException($"Contract #{dto.ContractID} not found");

            var request = new ServiceRequest
            {
                ContractID = dto.ContractID,
                ClientID = contract.ClientID,
                Description = dto.Description,
                Cost = dto.Cost,
                Status = RequestStatus.Pending,
                ReferenceNumber = GenerateReferenceNumber(),
                RequestedDate = DateTime.Now
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created service request #{RequestID} for contract #{ContractID}",
                request.ServiceRequestID, request.ContractID);

            return await GetServiceRequestByIdAsync(request.ServiceRequestID)
                ?? throw new InvalidOperationException("Failed to retrieve created request");
        }

        public async Task<ServiceRequestDto> UpdateServiceRequestAsync(int serviceRequestId, UpdateServiceRequestDto dto)
        {
            var request = await _context.ServiceRequests.FindAsync(serviceRequestId);
            if (request == null)
                throw new KeyNotFoundException($"Service request #{serviceRequestId} not found");

            // Can't modify completed requests
            if (request.Status == RequestStatus.Completed)
                throw new InvalidOperationException("Cannot update a completed service request");

            // Update fields
            if (!string.IsNullOrEmpty(dto.Description))
                request.Description = dto.Description;

            if (dto.Cost.HasValue && dto.Cost != request.Cost)
                request.Cost = dto.Cost.Value;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated service request #{RequestID}", serviceRequestId);

            return await GetServiceRequestByIdAsync(serviceRequestId)
                ?? throw new InvalidOperationException("Failed to retrieve updated request");
        }

        public async Task<ServiceRequestDto> UpdateServiceRequestStatusAsync(int serviceRequestId, RequestStatus status)
        {
            var request = await _context.ServiceRequests.FindAsync(serviceRequestId);
            if (request == null)
                throw new KeyNotFoundException($"Service request #{serviceRequestId} not found");

            var oldStatus = request.Status;
            request.Status = status;

            // Set completed date if status is Completed
            if (status == RequestStatus.Completed && oldStatus != RequestStatus.Completed)
                request.CompletedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Service request #{RequestID} status changed from {OldStatus} to {NewStatus}",
                serviceRequestId, oldStatus, status);

            return await GetServiceRequestByIdAsync(serviceRequestId)
                ?? throw new InvalidOperationException("Failed to retrieve updated request");
        }

        public async Task<bool> CancelServiceRequestAsync(int serviceRequestId)
        {
            var request = await _context.ServiceRequests.FindAsync(serviceRequestId);
            if (request == null) return false;

            if (request.Status == RequestStatus.Completed)
                throw new InvalidOperationException("Cannot cancel a completed service request");

            request.Status = RequestStatus.Cancelled;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cancelled service request #{RequestID}", serviceRequestId);
            return true;
        }

        public async Task<bool> DeleteServiceRequestAsync(int serviceRequestId)
        {
            var request = await _context.ServiceRequests.FindAsync(serviceRequestId);
            if (request == null) return false;

            // Only allow deletion of pending requests
            if (request.Status != RequestStatus.Pending)
                throw new InvalidOperationException("Only pending service requests can be deleted");

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted service request #{RequestID}", serviceRequestId);
            return true;
        }

        public async Task<List<ServiceRequestDto>> GetServiceRequestsByContractAsync(int contractId)
        {
            var requests = await _context.ServiceRequests
                .Include(r => r.Client)
                .Where(r => r.ContractID == contractId)
                .AsNoTracking()
                .ToListAsync();

            return requests.Select(r => new ServiceRequestDto
            {
                ServiceRequestID = r.ServiceRequestID,
                ContractID = r.ContractID,
                ClientID = r.ClientID,
                ClientName = r.Client?.Name ?? "Unknown",
                Description = r.Description,
                Cost = r.Cost,
                Status = r.Status,
                ReferenceNumber = r.ReferenceNumber ?? GenerateReferenceNumber(r.ServiceRequestID),
                RequestedDate = r.RequestedDate,
                CompletedDate = r.CompletedDate
            }).ToList();
        }

        public async Task<decimal> GetTotalServiceRequestCostAsync(int contractId)
        {
            return await _context.ServiceRequests
                .Where(r => r.ContractID == contractId && r.Status == RequestStatus.Completed)
                .SumAsync(r => r.Cost);
        }

        public async Task<int> GetServiceRequestCountByStatusAsync(RequestStatus status)
        {
            return await _context.ServiceRequests.CountAsync(r => r.Status == status);
        }

        private string GenerateReferenceNumber(int? id = null)
        {
            var prefix = "SR";
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var randomPart = new Random().Next(1000, 9999).ToString();

            if (id.HasValue)
                return $"{prefix}-{datePart}-{id.Value}";

            return $"{prefix}-{datePart}-{randomPart}";
        }
    }
}