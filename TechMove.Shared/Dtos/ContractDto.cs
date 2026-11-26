using static TechMove.Shared.EnumValues;

namespace TechMove.Shared.Dtos
{
    // Response DTO - Returns contract data
    public class ContractDto
    {
        public int ContractID { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; }
        public ServiceLevel ServiceLevel { get; set; } 
        public string? FilePath { get; set; }
        public DateTime UploadDate { get; set; }
    }

    // Request DTO - Create new contract
    public class CreateContractDto
    {
        public int ClientID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ServiceLevel ServiceLevel { get; set; }
    }

    // Request DTO - Update contract status
    public class UpdateContractStatusDto
    {
        public ContractStatus Status { get; set; }
    }
}