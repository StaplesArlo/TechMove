using Microsoft.AspNetCore.Mvc;
using TechMove.Shared.Dtos;
using TechMove.Shared.ViewModels;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IAuthService _authService;
    private readonly IClientService _clientService;
    private readonly IContractService _contractService;
    private readonly IServiceRequestService _serviceRequestService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        IAuthService authService,
        IClientService clientService,
        IContractService contractService,
        IServiceRequestService serviceRequestService,
        ILogger<DashboardController> logger)
    {
        _authService = authService;
        _clientService = clientService;
        _contractService = contractService;
        _serviceRequestService = serviceRequestService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var viewModel = new DashboardViewModel
        {
            Username = HttpContext.Session.GetString("Username") ?? "",
            UserRole = HttpContext.Session.GetString("UserRole") ?? "",
            ClientId = HttpContext.Session.GetInt32("ClientID"),
            IsAdmin = HttpContext.Session.GetString("UserRole") == UserRoles.Admin.ToString()
        };

        try
        {
            List<ClientDto> clients = new List<ClientDto>();
            List<ContractDto> contracts;
            List<ServiceRequestDto> serviceRequests;

            if (viewModel.IsAdmin)
            {
                // Admin sees all data
                clients = await _clientService.GetClientsAsync();
                contracts = await _contractService.GetContractsAsync();
                serviceRequests = await _serviceRequestService.GetServiceRequestsAsync();
            }
            else
            {
                // Client sees only their own data
                contracts = await _contractService.GetContractsAsync(clientId: viewModel.ClientId);
                serviceRequests = await _serviceRequestService.GetServiceRequestsAsync();
                serviceRequests = serviceRequests.Where(r => r.ClientID == viewModel.ClientId).ToList();
            }

            var activeStatus = ContractStatus.Active;
            var pendingStatus = RequestStatus.Pending;
            var completedStatus = RequestStatus.Completed;

            viewModel.TotalClients = clients.Count;
            viewModel.TotalContracts = contracts.Count;
            viewModel.ActiveContracts = contracts.Count(c => c.Status == activeStatus);
            viewModel.ExpiringContracts = contracts.Count(c => c.EndDate <= DateTime.Now.AddDays(30) && c.Status == activeStatus);

            viewModel.TotalRequests = serviceRequests.Count;
            viewModel.PendingRequests = serviceRequests.Count(r => r.Status == pendingStatus);
            viewModel.CompletedRequests = serviceRequests.Count(r => r.Status == completedStatus);

            // Get recent items for display (optional)
            viewModel.RecentContracts = contracts.OrderByDescending(c => c.UploadDate).Take(5).ToList();
            viewModel.RecentRequests = serviceRequests.OrderByDescending(r => r.RequestedDate).Take(5).ToList();

            return View(viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading dashboard");
            viewModel.ErrorMessage = "Unable to load dashboard data. Please make sure the API is running.";
            return View(viewModel);
        }
    }
}