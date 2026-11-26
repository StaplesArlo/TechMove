using Microsoft.EntityFrameworkCore;
using TechMove.API.Interfaces;
using TechMove.API.Data;
using TechMove.Shared.Dtos;
using TechMove.Shared.Helpers;
using static TechMove.Shared.EnumValues;
using TechMove.API.Models;

namespace TechMove.API.Services
{
    public class ContractService : IContractService
    {
        private readonly DBContext _context;
        private readonly ILogger<ContractService> _logger;
        private readonly IFileService _fileService;

        public ContractService(DBContext context, ILogger<ContractService> logger, IFileService fileService)
        {
            _context = context;
            _logger = logger;
            _fileService = fileService;
        }

        // ==================== GET CONTRACTS ====================
        public async Task<List<ContractDto>> GetContractsAsync(
            DateTime? startDate,
            DateTime? endDate,
            ContractStatus? status,
            string? searchString,
            string? sortOrder,
            ServiceLevel? serviceLevel,
            int? clientId)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .AsNoTracking()
                .AsQueryable();

            // Date filters
            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            // Status filter
            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);

            // Service level filter
            if (serviceLevel.HasValue)
                query = query.Where(c => c.ServiceLevel == serviceLevel.Value);

            // Client filter
            if (clientId.HasValue && clientId.Value > 0)
                query = query.Where(c => c.ClientID == clientId.Value);

            var contracts = await query.ToListAsync();

            // Search (in-memory for complex text search)
            if (!string.IsNullOrEmpty(searchString))
            {
                contracts = contracts.Where(c =>
                    (c.Client?.Name?.Contains(searchString, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    c.ServiceLevel.ToString().Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                    c.ContractID.ToString().Contains(searchString)).ToList();
            }

            // Apply sorting using SortHelper
            var customSorts = new Dictionary<string, Func<Contract, object>>
            {
                ["client"] = c => c.Client?.Name ?? "",
                ["status"] = c => c.Status.ToString(),
                ["serviceLevel"] = c => c.ServiceLevel.ToString(),
                ["startDate"] = c => c.StartDate,
                ["endDate"] = c => c.EndDate,
                ["id"] = c => c.ContractID
            };

            contracts = SortHelpers.ApplySorting(contracts, sortOrder, c => c.StartDate, customSorts).ToList();

            // Map to DTOs
            return contracts.Select(c => new ContractDto
            {
                ContractID = c.ContractID,
                ClientID = c.ClientID,
                ClientName = c.Client?.Name ?? "Unknown",
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                ServiceLevel = c.ServiceLevel,
                FilePath = c.FilePath,
                UploadDate = c.UploadDate
            }).ToList();
        }

        // ==================== GET CONTRACT BY ID ====================
        public async Task<ContractDto?> GetContractByIdAsync(int contractId)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ContractID == contractId);

            if (contract == null) return null;

            return new ContractDto
            {
                ContractID = contract.ContractID,
                ClientID = contract.ClientID,
                ClientName = contract.Client?.Name ?? "Unknown",
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                FilePath = contract.FilePath,
                UploadDate = contract.UploadDate
            };
        }

        // ==================== CREATE CONTRACT (ADMIN) ====================
        public async Task<ContractDto> CreateContractAsync(CreateContractDto dto)
        {
            // Validate dates
            if (dto.EndDate <= dto.StartDate)
                throw new ArgumentException("End date must be after start date");

            if (dto.StartDate.Date < DateTime.Now.Date)
                throw new ArgumentException("Start date cannot be before today");

            // Validate client exists
            var clientExists = await _context.Clients.AnyAsync(c => c.ClientID == dto.ClientID);
            if (!clientExists)
                throw new ArgumentException($"Client with ID {dto.ClientID} does not exist");

            var contract = new Contract
            {
                ClientID = dto.ClientID,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = ContractStatus.Draft,
                ServiceLevel = dto.ServiceLevel,
                UploadDate = DateTime.Now
            };

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created contract #{ContractID} for client ID {ClientID}",
                contract.ContractID, contract.ClientID);

            return new ContractDto
            {
                ContractID = contract.ContractID,
                ClientID = contract.ClientID,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                UploadDate = contract.UploadDate
            };
        }

        // ==================== UPLOAD SIGNED CONTRACT (CLIENT SIGN) ====================
        public async Task<ContractDto> UploadSignedContractAsync(int contractId, IFormFile file)
        {
            var contract = await _context.Contracts.FindAsync(contractId);
            if (contract == null)
                throw new KeyNotFoundException($"Contract #{contractId} not found");

            if (contract.Status != ContractStatus.Draft)
                throw new InvalidOperationException("Only draft contracts can be signed");

            // Delete the old file if it exists
            if (!string.IsNullOrEmpty(contract.FilePath))
                _fileService.DeleteFile(contract.FilePath);

            // Save the signed PDF
            var filePath = await _fileService.SaveFileAsync(file);

            contract.FilePath = filePath;
            contract.UploadDate = DateTime.Now;
            contract.Status = ContractStatus.Active;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Contract #{ContractId} signed and activated", contractId);

            return await GetContractByIdAsync(contractId) ?? throw new InvalidOperationException();
        }

        // ==================== DOWNLOAD CONTRACT ====================
        public async Task<byte[]> DownloadAgreementAsync(int contractId)
        {
            var contract = await _context.Contracts.FindAsync(contractId);
            if (contract == null)
                throw new KeyNotFoundException($"Contract #{contractId} not found");

            if (string.IsNullOrEmpty(contract.FilePath))
                throw new InvalidOperationException("No agreement file found for this contract");

            return await _fileService.GetFileAsync(contract.FilePath);
        }

        // ==================== GET CONTRACTS BY CLIENT ====================
        public async Task<List<ContractDto>> GetContractsByClientAsync(int clientId)
        {
            var contracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.ClientID == clientId)
                .AsNoTracking()
                .ToListAsync();

            return contracts.Select(c => new ContractDto
            {
                ContractID = c.ContractID,
                ClientID = c.ClientID,
                ClientName = c.Client?.Name ?? "Unknown",
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                ServiceLevel = c.ServiceLevel,
                FilePath = c.FilePath,
                UploadDate = c.UploadDate
            }).ToList();
        }

        // ==================== CAN CREATE SERVICE REQUEST ====================
        public async Task<bool> CanCreateServiceRequestAsync(int contractId)
        {
            var contract = await _context.Contracts
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ContractID == contractId);

            return contract != null && contract.Status == ContractStatus.Active;
        }

        // ==================== GET EXPIRING CONTRACTS ====================
        public async Task<List<ContractDto>> GetExpiringContractsAsync(int daysThreshold = 30)
        {
            var expiringContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.EndDate <= DateTime.Now.AddDays(daysThreshold)
                            && c.EndDate > DateTime.Now
                            && c.Status == ContractStatus.Active)
                .AsNoTracking()
                .ToListAsync();

            return expiringContracts.Select(c => new ContractDto
            {
                ContractID = c.ContractID,
                ClientID = c.ClientID,
                ClientName = c.Client?.Name ?? "Unknown",
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                ServiceLevel = c.ServiceLevel,
                FilePath = c.FilePath,
                UploadDate = c.UploadDate
            }).ToList();
        }

        // ==================== AUTO-EXPIRE CONTRACTS ====================
        public async Task<int> AutoUpdateExpiredContractsAsync()
        {
            var expiredContracts = await _context.Contracts
                .Where(c => c.EndDate < DateTime.Now && c.Status == ContractStatus.Active)
                .ToListAsync();

            foreach (var contract in expiredContracts)
            {
                contract.Status = ContractStatus.Expired;
                _logger.LogInformation("Auto-expired contract #{ContractId}", contract.ContractID);
            }

            await _context.SaveChangesAsync();
            return expiredContracts.Count;
        }
    }
}