using Microsoft.AspNetCore.Mvc;
using TechMove.Shared.Dtos;
using TechMove.Web.Interfaces;

namespace TechMove.Web.Controllers;

public class ClientController : Controller
{
    private readonly IClientService _clientService;
    private readonly ILogger<ClientController> _logger;

    public ClientController(IClientService clientService, ILogger<ClientController> logger)
    {
        _clientService = clientService;
        _logger = logger;
    }

    // GET: Client/Index_Client
    public async Task<IActionResult> Index_Client(string searchString, string sortOrder)
    {


        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentSort"] = sortOrder;
        ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        ViewData["DateSortParm"] = sortOrder == "date_asc" ? "date_desc" : "date_asc";

        var clients = await _clientService.GetClientsAsync(searchString, sortOrder);
        return View("Index_Client", clients);  
    }

    // GET: Client Details
    public async Task<IActionResult> ClientDetails(int id)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null)
            return NotFound();

        return View("ClientDetails", client); 
    }

    // GET: Client/CreateClient
    public IActionResult CreateClient()
    {
        return View("CreateClient"); 
    }

    // POST: Client/CreateClient
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateClient(CreateClientDto client)
    {

        if (ModelState.IsValid)
        {
            try
            {
                var result = await _clientService.CreateClientAsync(client);
                TempData["Success"] = $"Client '{result.Name}' created successfully!";
                return RedirectToAction(nameof(ClientDetails), new { id = result.ClientID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                ModelState.AddModelError("", "Failed to create client. " + ex.Message);
            }
        }
        return View("CreateClient", client);
    }

    // GET: Client/EditClient/5
    public async Task<IActionResult> EditClient(int id)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null)
            return NotFound();

        var updateDto = new UpdateClientDto
        {
            Name = client.Name,
            Email = client.Email,
            Phone = client.Phone,
            Region = client.Region
        };

        ViewBag.ClientId = id;
        return View("EditClient", updateDto);  
    }

    // POST: Client/EditClient/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditClient(int id, UpdateClientDto client)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var result = await _clientService.UpdateClientAsync(id, client);
                TempData["Success"] = $"Client '{result.Name}' updated successfully!";
                return RedirectToAction(nameof(ClientDetails), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating client");
                ModelState.AddModelError("", "Failed to update client. " + ex.Message);
            }
        }
        ViewBag.ClientId = id;
        return View("EditClient", client);
    }

    // GET: Client/RemoveClient/5
    public async Task<IActionResult> RemoveClient(int id)
    {
        var client = await _clientService.GetClientByIdAsync(id);
        if (client == null)
            return NotFound();

        return View("RemoveClient", client);  //  Fixed: RemoveClient.cshtml
    }

    // POST: Client/RemoveClient/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveClientConfirmed(int id)
    {
        try
        {
            var success = await _clientService.DeleteClientAsync(id);
            if (success)
            {
                TempData["Success"] = "Client deleted successfully!";
                return RedirectToAction(nameof(Index_Client));
            }
            else
            {
                TempData["Error"] = "Failed to delete client.";
                return RedirectToAction(nameof(Index_Client));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting client");
            TempData["Error"] = "Failed to delete client: " + ex.Message;
            return RedirectToAction(nameof(Index_Client));
        }
    }
}