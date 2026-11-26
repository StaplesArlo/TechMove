#nullable disable
using System;
using System.Collections.Generic;

namespace TechMove.API.Models;

public partial class Client
{
    public int ClientID { get; set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public string Email { get; set; }

    public string Region { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}