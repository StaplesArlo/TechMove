using System;
using System.Collections.Generic;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Models;

public class ServiceRequest
{
    public int ServiceRequestID { get; set; }
    public int ContractID { get; set; }
    public int ClientID { get; set; }
    public string Description { get; set; } = string.Empty;  // Default value
    public decimal Cost { get; set; }
    public RequestStatus Status { get; set; }
    public string? ReferenceNumber { get; set; }  // ✅ Make nullable
    public DateTime RequestedDate { get; set; }
    public DateTime? CompletedDate { get; set; }  // ✅ Already nullable

    public virtual Contract? Contract { get; set; }
    public virtual Client? Client { get; set; }
}