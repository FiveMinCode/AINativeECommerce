using System.Text.Json;

namespace ECommerce.AIOrchestrator.Services;

public class OrderHttpClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);

    public async Task<object?> GetOrderSummaryAsync()
    {
        try
        {
            return await httpClient.GetFromJsonAsync<object>("/api/orders/summary", _options);
        }
        catch (HttpRequestException ex)
        {
            return new { Error = $"Failed to get order summary: {ex.Message}", StatusCode = ex.StatusCode };
        }
    }
}