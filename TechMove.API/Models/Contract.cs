#nullable disable
using System;
using System.Collections.Generic;
using static TechMove.Shared.EnumValues;

namespace TechMove.API.Models;

public partial class Contract
{
    public int ContractID { get; set; }

    public int ClientID { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public ContractStatus Status { get; set; }

    public ServiceLevel ServiceLevel { get; set; }

    public string FilePath { get; set; }

    public DateTime UploadDate { get; set; }

    public virtual Client Client { get; set; }

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}