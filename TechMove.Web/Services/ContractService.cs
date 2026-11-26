using System.Text;
using System.Text.Json;
using TechMove.Shared.Dtos;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Services;

public class ContractService : IContractService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JsonSerializerOptions _jsonOptions;

    public ContractService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    private void SetAuthToken()
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<ContractDto>> GetContractsAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        ContractStatus? status = null,
        string? searchString = null,
        string? sortOrder = null,
        ServiceLevel? serviceLevel = null,
        int? clientId = null)
    {
        SetAuthToken();
        var query = BuildQueryString(
            ("startDate", startDate?.ToString("yyyy-MM-dd")),
            ("endDate", endDate?.ToString("yyyy-MM-dd")),
            ("status", status?.ToString()),
            ("searchString", searchString),
            ("sortOrder", sortOrder),
            ("serviceLevel", serviceLevel?.ToString()),
            ("clientId", clientId?.ToString()));

        var response = await _httpClient.GetAsync($"api/contract{query}");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ContractDto>>(json, _jsonOptions) ?? new List<ContractDto>();
    }

    public async Task<ContractDto?> GetContractByIdAsync(int contractId)
    {
        SetAuthToken();
        var response = await _httpClient.GetAsync($"api/contract/{contractId}");
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ContractDto>(json, _jsonOptions);
    }

    public async Task<ContractDto> CreateContractAsync(CreateContractDto contract)
    {
        SetAuthToken();
        var content = new StringContent(JsonSerializer.Serialize(contract), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/contract", content);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ContractDto>(json, _jsonOptions)!;
    }

    // Upload file - send as multipart form data
    public async Task<bool> UploadAgreementAsync(int contractId, IFormFile file)
    {
        SetAuthToken();
        using var formData = new MultipartFormDataContent();
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        stream.Position = 0;
        var fileContent = new ByteArrayContent(stream.ToArray());
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        formData.Add(fileContent, "file", file.FileName);

        var response = await _httpClient.PostAsync($"api/contract/{contractId}/upload", formData);
        return response.IsSuccessStatusCode;
    }

    //  Sign contract - upload signed PDF
    public async Task<bool> SignContractAsync(int contractId, IFormFile signedFile)
    {
        SetAuthToken();
        using var formData = new MultipartFormDataContent();
        using var stream = new MemoryStream();
        await signedFile.CopyToAsync(stream);
        stream.Position = 0;
        var fileContent = new ByteArrayContent(stream.ToArray());
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(signedFile.ContentType);
        formData.Add(fileContent, "file", signedFile.FileName);

        var response = await _httpClient.PostAsync($"api/contract/{contractId}/sign", formData);
        return response.IsSuccessStatusCode;
    }

    //  Download file - returns byte array
    public async Task<byte[]> DownloadContractAsync(int contractId)
    {
        SetAuthToken();
        var response = await _httpClient.GetAsync($"api/contract/{contractId}/download");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    public async Task<bool> UpdateContractStatusAsync(int contractId, ContractStatus status)
    {
        SetAuthToken();
        var dto = new { status = status.ToString() };
        var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
        var response = await _httpClient.PatchAsync($"api/contract/{contractId}/status", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteContractAsync(int contractId)
    {
        SetAuthToken();
        var response = await _httpClient.DeleteAsync($"api/contract/{contractId}");
        return response.IsSuccessStatusCode;
    }

    private string BuildQueryString(params (string key, string? value)[] parameters)
    {
        var filtered = parameters.Where(p => !string.IsNullOrEmpty(p.value))
                                 .Select(p => $"{p.key}={Uri.EscapeDataString(p.value!)}");
        return filtered.Any() ? $"?{string.Join("&", filtered)}" : "";
    }
}