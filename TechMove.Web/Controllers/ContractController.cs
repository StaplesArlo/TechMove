using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.Shared.Dtos;
using TechMove.Shared.ViewModels;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Controllers;

public class ContractController : Controller
{
    private readonly IContractService _contractService;
    private readonly IClientService _clientService;
    private readonly IAuthService _authService;
    private readonly ILogger<ContractController> _logger;

    public ContractController(
        IContractService contractService,
        IClientService clientService,
        IAuthService authService,
        ILogger<ContractController> logger)
    {
        _contractService = contractService;
        _clientService = clientService;
        _authService = authService;
        _logger = logger;
    }

    // ==================== INDEX ====================
    public async Task<IActionResult> Index_Contract(
        string searchString,
        string sortOrder,
        DateTime? startDate,
        DateTime? endDate,
        ContractStatus? status,
        ServiceLevel? serviceLevel,
        int? clientId)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var userRole = HttpContext.Session.GetString("UserRole");
        var currentClientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        if (!isAdmin)
        {
            clientId = currentClientId;
        }

        var viewModel = new ContractViewModel
        {
            Contracts = await _contractService.GetContractsAsync(startDate, endDate, status, searchString, sortOrder, serviceLevel, clientId),
            SearchString = searchString,
            SortOrder = sortOrder,
            StartDate = startDate,
            EndDate = endDate,
            Status = status,
            ServiceLevel = serviceLevel,
            ClientId = clientId,
            IsAdmin = isAdmin,
            CurrentClientId = currentClientId
        };

        if (isAdmin)
        {
            viewModel.Clients = await _clientService.GetClientsAsync();
            ViewData["Clients"] = new SelectList(viewModel.Clients, "ClientID", "Name", clientId);
        }

        return View(viewModel);
    }

    // ==================== DETAILS ====================
    public async Task<IActionResult> ContractDetails(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var contract = await _contractService.GetContractByIdAsync(id);
        if (contract == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        if (!isAdmin && contract.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        var viewModel = new ContractViewModel
        {
            Contract = contract,
            IsAdmin = isAdmin,
            CurrentClientId = clientId
        };

        return View(viewModel);
    }

    // ==================== ADMIN ONLY: CREATE ====================
    public async Task<IActionResult> NewContract()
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

        var viewModel = new ContractViewModel();
        viewModel.Clients = await _clientService.GetClientsAsync();
        ViewData["ClientID"] = new SelectList(viewModel.Clients, "ClientID", "Name");

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewContract(ContractViewModel viewModel, IFormFile agreementFile)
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

        if (agreementFile == null || agreementFile.Length == 0)
        {
            ModelState.AddModelError("", "Please upload a signed agreement PDF");
        }
        else if (agreementFile.ContentType != "application/pdf")
        {
            ModelState.AddModelError("", "Only PDF files are allowed");
        }

        if (ModelState.IsValid)
        {
            try
            {
                var result = await _contractService.CreateContractAsync(viewModel.CreateContract!);
                await _contractService.UploadAgreementAsync(result.ContractID, agreementFile);
                TempData["Success"] = $"Contract #{result.ContractID} created successfully!";
                return RedirectToAction(nameof(ContractDetails), new { id = result.ContractID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating contract");
                ModelState.AddModelError("", "Failed to create contract");
            }
        }

        viewModel.Clients = await _clientService.GetClientsAsync();
        ViewData["ClientID"] = new SelectList(viewModel.Clients, "ClientID", "Name", viewModel.CreateContract?.ClientID);
        return View(viewModel);
    }

    // ==================== CLIENT ONLY: SIGN ====================
    public async Task<IActionResult> SignContract(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var contract = await _contractService.GetContractByIdAsync(id);
        if (contract == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        if (!isAdmin && contract.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        if (contract.Status != ContractStatus.Draft)
        {
            TempData["Error"] = "This contract has already been signed";
            return RedirectToAction(nameof(ContractDetails), new { id });
        }

        var viewModel = new ContractViewModel
        {
            Contract = contract,
            IsAdmin = isAdmin,
            CurrentClientId = clientId
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignContract(int id, IFormFile signedFile)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (signedFile == null || signedFile.Length == 0)
        {
            TempData["Error"] = "Please select a signed PDF file";
            return RedirectToAction(nameof(SignContract), new { id });
        }

        if (signedFile.ContentType != "application/pdf")
        {
            TempData["Error"] = "Only PDF files are allowed";
            return RedirectToAction(nameof(SignContract), new { id });
        }

        var success = await _contractService.SignContractAsync(id, signedFile);

        if (success)
        {
            TempData["Success"] = "Contract signed successfully!";
        }
        else
        {
            TempData["Error"] = "Failed to sign contract";
        }

        return RedirectToAction(nameof(ContractDetails), new { id });
    }
 
    // ==================== DOWNLOAD ====================
    public async Task<IActionResult> DownloadContract(int id)
    {
        if (!_authService.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var contract = await _contractService.GetContractByIdAsync(id);
        if (contract == null) return NotFound();

        var userRole = HttpContext.Session.GetString("UserRole");
        var clientId = HttpContext.Session.GetInt32("ClientID");
        var isAdmin = userRole == UserRoles.Admin.ToString();

        if (!isAdmin && contract.ClientID != clientId)
        {
            return RedirectToAction("AccessDenied", "Auth");
        }

        var fileBytes = await _contractService.DownloadContractAsync(id);
        var fileName = $"Contract_{contract.ContractID}_{contract.ClientName}.pdf";

        return File(fileBytes, "application/pdf", fileName);
    }
}