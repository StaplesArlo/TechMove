using Microsoft.AspNetCore.Mvc;
using TechMove.API.Interfaces;
using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceRequestController : ControllerBase
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly ILogger<ServiceRequestController> _logger;

        public ServiceRequestController(
            IServiceRequestService serviceRequestService,
            ILogger<ServiceRequestController> logger)
        {
            _serviceRequestService = serviceRequestService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceRequests(
            [FromQuery] string? searchString,
            [FromQuery] string? sortOrder,
            [FromQuery] RequestStatus? status,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var requests = await _serviceRequestService.GetAllServiceRequestsAsync(
                searchString, sortOrder, status, fromDate, toDate);

            return Ok(requests);
        }

        [HttpGet("{serviceRequestId}")]
        public async Task<IActionResult> GetServiceRequest(int serviceRequestId)
        {
            var request = await _serviceRequestService.GetServiceRequestByIdAsync(serviceRequestId);
            if (request == null)
                return NotFound(new { message = $"Service request #{serviceRequestId} not found" });

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> CreateServiceRequest([FromBody] CreateServiceRequestDto dto)
        {
            try
            {
                var result = await _serviceRequestService.CreateServiceRequestAsync(dto);
                return CreatedAtAction(nameof(GetServiceRequest), new { serviceRequestId = result.ServiceRequestID }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{serviceRequestId}")]
        public async Task<IActionResult> UpdateServiceRequest(int serviceRequestId, [FromBody] UpdateServiceRequestDto dto)
        {
            try
            {
                var result = await _serviceRequestService.UpdateServiceRequestAsync(serviceRequestId, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{serviceRequestId}/status")]
        public async Task<IActionResult> UpdateRequestStatus(int serviceRequestId, [FromBody] UpdateRequestStatusDto dto)
        {
            try
            {
                var result = await _serviceRequestService.UpdateServiceRequestStatusAsync(serviceRequestId, dto.Status);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("{serviceRequestId}/cancel")]
        public async Task<IActionResult> CancelServiceRequest(int serviceRequestId)
        {
            try
            {
                var result = await _serviceRequestService.CancelServiceRequestAsync(serviceRequestId);
                if (!result)
                    return NotFound(new { message = $"Service request #{serviceRequestId} not found" });

                return Ok(new { message = $"Service request #{serviceRequestId} cancelled successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{serviceRequestId}")]
        public async Task<IActionResult> DeleteServiceRequest(int serviceRequestId)
        {
            try
            {
                var result = await _serviceRequestService.DeleteServiceRequestAsync(serviceRequestId);
                if (!result)
                    return NotFound(new { message = $"Service request #{serviceRequestId} not found" });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("by-contract/{contractId}")]
        public async Task<IActionResult> GetServiceRequestsByContract(int contractId)
        {
            var requests = await _serviceRequestService.GetServiceRequestsByContractAsync(contractId);
            return Ok(requests);
        }

        [HttpGet("by-contract/{contractId}/total-cost")]
        public async Task<IActionResult> GetTotalServiceRequestCost(int contractId)
        {
            var totalCost = await _serviceRequestService.GetTotalServiceRequestCostAsync(contractId);
            return Ok(new { contractId, totalCostZAR = totalCost });
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetServiceRequestSummary()
        {
            var summary = new
            {
                pending = await _serviceRequestService.GetServiceRequestCountByStatusAsync(RequestStatus.Pending),
                inProgress = await _serviceRequestService.GetServiceRequestCountByStatusAsync(RequestStatus.InProgress),
                completed = await _serviceRequestService.GetServiceRequestCountByStatusAsync(RequestStatus.Completed),
                cancelled = await _serviceRequestService.GetServiceRequestCountByStatusAsync(RequestStatus.Cancelled)
            };

            return Ok(summary);
        }
    }
}