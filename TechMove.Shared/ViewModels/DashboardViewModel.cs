using TechMove.Shared.Dtos;

namespace TechMove.Shared.ViewModels
{
    public class DashboardViewModel
    {
        // Statistics
        public int TotalClients { get; set; }
        public int TotalContracts { get; set; }
        public int ActiveContracts { get; set; }
        public int ExpiringContracts { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int CompletedRequests { get; set; }

        // User Info
        public bool IsAdmin { get; set; }
        public string UserRole { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public int? ClientId { get; set; }

        // Data Lists (if needed for charts)
        public List<ContractDto> RecentContracts { get; set; } = new();
        public List<ServiceRequestDto> RecentRequests { get; set; } = new();

        // Error Handling
        public string? ErrorMessage { get; set; }
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    }
}