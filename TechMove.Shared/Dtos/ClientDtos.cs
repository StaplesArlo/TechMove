namespace TechMove.Shared.Dtos
{
    // Response DTO - Returns client data
    public class ClientDto
    {
        public int ClientID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    // Request DTO - Create new client
    public class CreateClientDto
    {
        public int ClientID { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Region { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Request DTO - Update existing client
    public class UpdateClientDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Region { get; set; }
    }
}