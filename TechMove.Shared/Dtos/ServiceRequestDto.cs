using static TechMove.Shared.EnumValues;

namespace TechMove.Shared.Dtos
{
    // Response DTO - Returns service request data
    public class ServiceRequestDto
    {
        public int ServiceRequestID { get; set; }
        public int ContractID { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public RequestStatus Status { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    // Request DTO - Create new service request
    public class CreateServiceRequestDto
    {
        public int ContractID { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Cost { get; set; }
    }

    // Request DTO - Update existing service request
    public class UpdateServiceRequestDto
    {
        public string? Description { get; set; }
        public decimal? Cost { get; set; }
    }

    // Request DTO - Update service request status (USES ENUM)
    public class UpdateRequestStatusDto
    {
        public RequestStatus Status { get; set; }
    }
}