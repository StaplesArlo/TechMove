using TechMove.Shared.Dtos;
using static TechMove.Shared.EnumValues;

namespace TechMove.Shared.ViewModels
{
    public class ContractViewModel
    {
        // Collection for list views
        public List<ContractDto> Contracts { get; set; } = new();

        // Single contract for details
        public ContractDto? Contract { get; set; }

        // Form DTOs
        public CreateContractDto? CreateContract { get; set; }
        public UpdateContractStatusDto? UpdateStatus { get; set; }

        // Filter properties
        public string? SearchString { get; set; }
        public string? SortOrder { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ContractStatus? Status { get; set; }
        public ServiceLevel? ServiceLevel { get; set; }
        public int? ClientId { get; set; }

        // Dropdown data
        public List<ClientDto>? Clients { get; set; }

        // User context
        public bool IsAdmin { get; set; }
        public int? CurrentClientId { get; set; }

        // UI State
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
    }
}