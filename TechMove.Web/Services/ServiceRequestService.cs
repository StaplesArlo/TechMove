using System.Text;
using System.Text.Json;
using TechMove.Shared.Dtos;
using TechMove.Shared.Helpers;
using TechMove.Web.Interfaces;
using static TechMove.Shared.EnumValues;

namespace TechMove.Web.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ServiceRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<List<ServiceRequestDto>> GetServiceRequestsAsync(
            string? searchString = null,
            string? sortOrder = null,
            RequestStatus? status = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var query = QueryHelper.BuildQueryString(
                ("searchString", searchString),
                ("sortOrder", sortOrder),
                ("status", status?.ToString()),
                ("fromDate", fromDate?.ToString("yyyy-MM-dd")),
                ("toDate", toDate?.ToString("yyyy-MM-dd")));

            var response = await _httpClient.GetAsync($"api/servicerequest{query}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ServiceRequestDto>>(json, _jsonOptions) ?? new List<ServiceRequestDto>();
        }

        public async Task<ServiceRequestDto?> GetServiceRequestByIdAsync(int serviceRequestId)
        {
            var response = await _httpClient.GetAsync($"api/servicerequest/{serviceRequestId}");
            if (!response.IsSuccessStatusCode) return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ServiceRequestDto>(json, _jsonOptions);
        }

        public async Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestDto request)
        {
            var content = new StringContent(JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/servicerequest", content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ServiceRequestDto>(json, _jsonOptions)!;
        }

        public async Task<ServiceRequestDto> UpdateServiceRequestAsync(int serviceRequestId, UpdateServiceRequestDto request)
        {
            var content = new StringContent(JsonSerializer.Serialize(request, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/servicerequest/{serviceRequestId}", content);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ServiceRequestDto>(json, _jsonOptions)!;
        }

        public async Task<bool> UpdateServiceRequestStatusAsync(int serviceRequestId, RequestStatus status)
        {
            var dto = new UpdateRequestStatusDto { Status = status };
            var content = new StringContent(JsonSerializer.Serialize(dto, _jsonOptions), Encoding.UTF8, "application/json");
            var response = await _httpClient.PatchAsync($"api/servicerequest/{serviceRequestId}/status", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelServiceRequestAsync(int serviceRequestId)
        {
            var response = await _httpClient.PostAsync($"api/servicerequest/{serviceRequestId}/cancel", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteServiceRequestAsync(int serviceRequestId)
        {
            var response = await _httpClient.DeleteAsync($"api/servicerequest/{serviceRequestId}");
            return response.IsSuccessStatusCode;
        }

        // Additional helper methods for analytics/summaries
        public async Task<decimal> GetTotalServiceRequestCostAsync(int contractId)
        {
            var response = await _httpClient.GetAsync($"api/servicerequest/summary/cost/{contractId}");
            if (!response.IsSuccessStatusCode) return 0;
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Dictionary<string, object>>(json, _jsonOptions);
            return result != null && result.ContainsKey("totalCost") ? Convert.ToDecimal(result["totalCost"]) : 0;
        }

        public async Task<int> GetServiceRequestCountByStatusAsync(RequestStatus status)
        {
            var response = await _httpClient.GetAsync($"api/servicerequest/summary/count/{status}");
            if (!response.IsSuccessStatusCode) return 0;
            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Dictionary<string, object>>(json, _jsonOptions);
            return result != null && result.ContainsKey("count") ? Convert.ToInt32(result["count"]) : 0;
        }

        public async Task<List<ServiceRequestDto>> GetServiceRequestsByContractAsync(int contractId)
        {
            var response = await _httpClient.GetAsync($"api/servicerequest/contract/{contractId}");
            if (!response.IsSuccessStatusCode) return new List<ServiceRequestDto>();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ServiceRequestDto>>(json, _jsonOptions) ?? new List<ServiceRequestDto>();
        }
    }
}