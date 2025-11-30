using ECommerce.AIOrchestrator.Services;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Text.Json;

namespace ECommerce.AIOrchestrator.Plugins;

public class ECommercePlugin
{
    private readonly ProductHttpClient _productService;
    private readonly OrderHttpClient _orderService;

    public ECommercePlugin(ProductHttpClient productService, OrderHttpClient orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    [KernelFunction, Description("Gets the details for a specific product by its ID.")]
    public async Task<string> GetProductById(
        [Description("The unique ID of the product.")] int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return JsonSerializer.Serialize(product);
    }

    [KernelFunction, Description("Gets a list of all available products.")]
    public async Task<string> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();
        return JsonSerializer.Serialize(products);
    }

    [KernelFunction, Description("Gets a summary of all orders, including total orders and revenue.")]
    public async Task<string> GetOrderSummary()
    {
        var summary = await _orderService.GetOrderSummaryAsync();
        return JsonSerializer.Serialize(summary);
    }
}