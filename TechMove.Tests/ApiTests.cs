using System.Net;
using System.Net.Http.Json;
using TechMove.Shared.Dtos;
using Xunit;

namespace TechMove.Tests;

public class ApiTests
{
    private readonly HttpClient _client;

    public ApiTests()
    {
        _client = new HttpClient();
        _client.BaseAddress = new Uri("https://localhost:7233/");
    }

    // ==================== CONTRACT TESTS ====================

    [Fact]
    public async Task GetContracts_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/contract");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetContracts_ReturnsJsonData()
    {
        // Act
        var response = await _client.GetAsync("/api/contract");
        var json = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotNull(json);
        Assert.NotEmpty(json);
    }

    [Fact]
    public async Task GetContracts_ReturnsListOfContracts()
    {
        // Act
        var contracts = await _client.GetFromJsonAsync<List<ContractDto>>("/api/contract");

        // Assert
        Assert.NotNull(contracts);
    }

    [Fact]
    public async Task GetContractById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/contract/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ==================== CLIENT TESTS ====================

    [Fact]
    public async Task GetClients_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/client");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetClients_ReturnsJsonData()
    {
        // Act
        var response = await _client.GetAsync("/api/client");
        var json = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotNull(json);
        Assert.NotEmpty(json);
    }

    [Fact]
    public async Task GetClients_ReturnsListOfClients()
    {
        // Act
        var clients = await _client.GetFromJsonAsync<List<ClientDto>>("/api/client");

        // Assert
        Assert.NotNull(clients);
    }

    [Fact]
    public async Task GetClientById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/client/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ==================== SERVICE REQUEST TESTS ====================

    [Fact]
    public async Task GetServiceRequests_ReturnsSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/servicerequest");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetServiceRequests_ReturnsJsonData()
    {
        // Act
        var response = await _client.GetAsync("/api/servicerequest");
        var json = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotNull(json);
    }

    [Fact]
    public async Task GetServiceRequestById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/servicerequest/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ==================== CREATE TESTS ====================

    [Fact]
    public async Task CreateContract_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var invalidContract = new
        {
            ClientID = 0,
            StartDate = DateTime.Now.ToString("yyyy-MM-dd"),
            EndDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/contract", invalidContract);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateClient_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var invalidClient = new
        {
            Name = "",
            Email = "notanemail"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/client", invalidClient);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}