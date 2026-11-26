using Microsoft.AspNetCore.Mvc;
using TechMove.API.Interfaces;
using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContractController : ControllerBase
    {
        private readonly IContractService _contractService;
        private readonly ILogger<ContractController> _logger;

        public ContractController(IContractService contractService, ILogger<ContractController> logger)
        {
            _contractService = contractService;
            _logger = logger;
        }

        // GET: api/contract
        [HttpGet]
        public async Task<IActionResult> GetContracts(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] ContractStatus? status,
            [FromQuery] string? searchString,
            [FromQuery] string? sortOrder,
            [FromQuery] ServiceLevel? serviceLevel,
            [FromQuery] int? clientId)
        {
            var contracts = await _contractService.GetContractsAsync(
                startDate, endDate, status, searchString, sortOrder, serviceLevel, clientId);
            return Ok(contracts);
        }

        // GET: api/contract/{id}
        [HttpGet("{contractId}")]
        public async Task<IActionResult> GetContract(int contractId)
        {
            var contract = await _contractService.GetContractByIdAsync(contractId);
            if (contract == null)
                return NotFound(new { message = $"Contract #{contractId} not found" });
            return Ok(contract);
        }

        // POST: api/contract (Admin only - creates draft contract)
        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] CreateContractDto dto)
        {
            try
            {
                var result = await _contractService.CreateContractAsync(dto);
                return CreatedAtAction(nameof(GetContract), new { contractId = result.ContractID }, result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/contract/{id}/upload (Admin only - upload unsigned agreement)
        [HttpPost("{contractId}/upload")]
        public async Task<IActionResult> UploadAgreement(int contractId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "Please select a file to upload" });

                if (file.ContentType != "application/pdf")
                    return BadRequest(new { message = "Only PDF files are allowed" });

                var result = await _contractService.UploadSignedContractAsync(contractId, file);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/contract/{id}/sign (Client only - upload signed agreement)
        [HttpPost("{contractId}/sign")]
        public async Task<IActionResult> SignContract(int contractId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "Please select a signed PDF file" });

                if (file.ContentType != "application/pdf")
                    return BadRequest(new { message = "Only PDF files are allowed" });

                var result = await _contractService.UploadSignedContractAsync(contractId, file);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/contract/{id}/download (Both roles - download contract PDF)
        [HttpGet("{contractId}/download")]
        public async Task<IActionResult> DownloadContract(int contractId)
        {
            try
            {
                var fileBytes = await _contractService.DownloadAgreementAsync(contractId);
                var contract = await _contractService.GetContractByIdAsync(contractId);
                var fileName = $"Contract_{contractId}_{contract?.ClientName ?? "Agreement"}.pdf";
                return File(fileBytes, "application/pdf", fileName);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // GET: api/contract/by-client/{clientId}
        [HttpGet("by-client/{clientId}")]
        public async Task<IActionResult> GetContractsByClient(int clientId)
        {
            var contracts = await _contractService.GetContractsByClientAsync(clientId);
            return Ok(contracts);
        }

        // GET: api/contract/{id}/can-create-request
        [HttpGet("{contractId}/can-create-request")]
        public async Task<IActionResult> CanCreateServiceRequest(int contractId)
        {
            var canCreate = await _contractService.CanCreateServiceRequestAsync(contractId);
            return Ok(new { contractId, canCreate });
        }

        // GET: api/contract/expiring
        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiringContracts([FromQuery] int daysThreshold = 30)
        {
            var contracts = await _contractService.GetExpiringContractsAsync(daysThreshold);
            return Ok(contracts);
        }

        // POST: api/contract/auto-expire (Background job)
        [HttpPost("auto-expire")]
        public async Task<IActionResult> AutoUpdateExpiredContracts()
        {
            var count = await _contractService.AutoUpdateExpiredContractsAsync();
            return Ok(new { message = $"Auto-expired {count} contracts", count });
        }
    }
}