using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.Shared.Dtos;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Controllers;

public class ServiceRequestController : Controller
{
    private readonly IServiceRequestService _serviceRequestService;
    private readonly IContractService _contractService;
    private readonly IAuthService _authService;
    private readonly ILogger<ServiceRequestController> _logger;

    public ServiceRequestController(IServiceRequestService serviceRequestService, IContractService contractService, IAuthService authService, ILogger<ServiceRequestController> logger)
    {
        _serviceRequestService = serviceRequestService;
        _contractService = contractService;
        _authService = authService;
        _logger = logger;
    }

    // GET: ServiceRequest/Index_ServiceRequest
    public async Task<IActionResult> Index_ServiceRequest(
        string searchString,
        string sortOrder,
        RequestStatus? status,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        List<ServiceRequestDto> requests;

        if (isAdmin)
        {
            // Admin sees ALL requests
            requests = await _serviceRequestService.GetServiceRequestsAsync(searchString, sortOrder, status, fromDate, toDate);
        }
        else
        {
            // Client sees ONLY their own requests
            var allRequests = await _serviceRequestService.GetServiceRequestsAsync(searchString, sortOrder, status, fromDate, toDate);
            requests = allRequests.Where(r => r.ClientID == clientId).ToList();
        }

        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentSort"] = sortOrder;
        ViewData["CurrentStatus"] = status;
        ViewData["FromDate"] = fromDate;
        ViewData["ToDate"] = toDate;

        return View("Index_ServiceRequest", requests);
    }

    // GET: ServiceRequest/Details/5
    public async Task<IActionResult> Details(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var request = await _serviceRequestService.GetServiceRequestByIdAsync(id);
        if (request == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        // Check if client is trying to access someone else's request
        if (!isAdmin && request.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        return View("Details", request);
    }

    // GET: ServiceRequest/NewRequest (Both Admin and Client can create)
    public async Task<IActionResult> NewRequest()
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        List<ContractDto> contracts;

        if (isAdmin)
        {
            // Admin sees all active contracts
            contracts = await _contractService.GetContractsAsync();
            ViewBag.Contracts = new SelectList(contracts.Where(c => c.Status == ContractStatus.Active), "ContractID", "ContractID");
        }
        else
        {
            // Client sees only their own active contracts
            contracts = await _contractService.GetContractsAsync(clientId: clientId);
            ViewBag.Contracts = new SelectList(contracts.Where(c => c.Status == ContractStatus.Active), "ContractID", "ContractID");
        }

        ViewBag.Contracts = new SelectList(contracts, "ContractID", "ContractID");
        return View("NewRequest");
    }

    // POST: ServiceRequest/NewRequest
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewRequest(CreateServiceRequestDto request)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var result = await _serviceRequestService.CreateServiceRequestAsync(request);
                TempData["Success"] = $"Service request #{result.ServiceRequestID} created successfully!";
                return RedirectToAction(nameof(Details), new { id = result.ServiceRequestID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service request");
                ModelState.AddModelError("", ex.Message);
            }
        }

        // Reload contracts on error
        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        List<ContractDto> contracts;

        if (isAdmin)
        {
            contracts = await _contractService.GetContractsAsync();
            ViewBag.Contracts = new SelectList(contracts.Where(c => c.Status == ContractStatus.Active), "ContractID", "ContractID");
        }
        else
        {
            contracts = await _contractService.GetContractsAsync(clientId: clientId);
            ViewBag.Contracts = new SelectList(contracts.Where(c => c.Status == ContractStatus.Active), "ContractID", "ContractID");
        }

        ViewBag.Contracts = new SelectList(contracts, "ContractID", "ContractID");
        return View("NewRequest", request);
    }

    // GET: ServiceRequest/CancelRequest/5
    public async Task<IActionResult> CancelRequest(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var request = await _serviceRequestService.GetServiceRequestByIdAsync(id);
        if (request == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        // Check if client is trying to cancel someone else's request
        if (!isAdmin && request.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        return View("CancelRequest", request);
    }

    // POST: ServiceRequest/CancelRequest/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelRequestConfirmed(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var success = await _serviceRequestService.CancelServiceRequestAsync(id);
        if (success)
            TempData["Success"] = $"Service request #{id} cancelled successfully";
        else
            TempData["Error"] = "Failed to cancel service request";

        return RedirectToAction(nameof(Index_ServiceRequest));
    }

    // GET: ServiceRequest/EditRequest/5
    public async Task<IActionResult> EditRequest(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var request = await _serviceRequestService.GetServiceRequestByIdAsync(id);
        if (request == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        // Check if client is trying to edit someone else's request
        if (!isAdmin && request.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        var updateDto = new UpdateServiceRequestDto
        {
            Description = request.Description,
            Cost = request.Cost
        };

        return View("EditRequest", updateDto);
    }

    // POST: ServiceRequest/EditRequest/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRequest(int id, UpdateServiceRequestDto dto)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var result = await _serviceRequestService.UpdateServiceRequestAsync(id, dto);
                TempData["Success"] = $"Service request #{id} updated successfully!";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service request");
                ModelState.AddModelError("", ex.Message);
            }
        }
        return View("EditRequest", dto);
    }

    // POST: ServiceRequest/Delete (Admin only)
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var userRole = HttpContext.Session.GetString("UserRole");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        if (!isAdmin)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        var success = await _serviceRequestService.DeleteServiceRequestAsync(id);
        if (success)
            TempData["Success"] = "Service request deleted successfully";
        else
            TempData["Error"] = "Failed to delete service request";

        return RedirectToAction(nameof(Index_ServiceRequest));
    }
}