using System.Text.Json;

namespace ECommerce.AIOrchestrator.Services;

public class ProductHttpClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);

    public async Task<object?> GetProductByIdAsync(int id)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<object>($"/api/products/{id}", _options);
        }
        catch (HttpRequestException ex)
        {
            return new { Error = $"Failed to get product: {ex.Message}", StatusCode = ex.StatusCode };
        }
    }

    public async Task<object?> GetAllProductsAsync()
    {
        try
        {
            return await httpClient.GetFromJsonAsync<object[]>("/api/products", _options);
        }
        catch (HttpRequestException ex)
        {
            return new { Error = $"Failed to get all products: {ex.Message}", StatusCode = ex.StatusCode };
        }
    }
}