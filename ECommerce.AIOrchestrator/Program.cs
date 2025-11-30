using ECommerce.AIOrchestrator.Plugins;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Planning.Handlebars;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);



// Add Semantic Kernel
#pragma warning disable SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
builder.Services.AddKernel()
    .AddOllamaChatCompletion(
        modelId: builder.Configuration["Ollama:Model"] ?? "mistral",
        //
        // FIX: The parameter 'baseUrl' was renamed to 'endpoint' in newer versions.
        //
        endpoint: new Uri(builder.Configuration["Ollama:Url"] ?? "http://localhost:11434")
    );
#pragma warning restore SKEXP0070 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

// Add custom plugin(s)
builder.Services.AddSingleton<ECommercePlugin>();

// Add the Handlebars Planner
// Note: The SKEXP0060 warning is now suppressed in the .csproj file.
#pragma warning disable SKEXP0060 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
builder.Services.AddSingleton<HandlebarsPlanner>(sp => new HandlebarsPlanner(new HandlebarsPlannerOptions
{
    AllowLoops = true
}));
#pragma warning restore SKEXP0060 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// AI Endpoint
#pragma warning disable SKEXP0060 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
app.MapPost("/api/ai/ask", async (
    Kernel kernel,
    ECommercePlugin plugin,
    HttpRequest request,
    ILogger<Program> logger) =>
{
    using var reader = new StreamReader(request.Body);
    var userPrompt = await reader.ReadToEndAsync();

    if (string.IsNullOrWhiteSpace(userPrompt))
        return Results.BadRequest("Prompt cannot be empty.");

    // Import Plugins
    kernel.Plugins.AddFromObject(plugin, "ECommerce");

    // Create Chat History
    var history = new ChatHistory();
    history.AddSystemMessage(@"
        You are a helpful E-Commerce Assistant.
        Use the provided tools to look up real data (Orders, Products).
        Do not make up IDs. 
        Your final response must be a JSON object with 'narrative' and 'data' fields.
    ");
    history.AddUserMessage(userPrompt);

    // Configure Automatic Tool Calling
    // This uses the stable OpenAI settings which Ollama's /v1 endpoint understands.
    var settings = new OpenAIPromptExecutionSettings
    {
        ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
    };

    try
    {
        var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

        var result = await chatCompletionService.GetChatMessageContentAsync(
            history,
            settings,
            kernel
        );

        var responseText = result.Content;

        // Cleanup Markdown if the model adds it
        responseText = responseText?.Replace("```json", "").Replace("```", "").Trim();

        // Try to return JSON, fallback to text if the model failed to format
        try
        {
            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseText ?? "{}");
            return Results.Ok(jsonResponse);
        }
        catch
        {
            return Results.Ok(new
            {
                narrative = responseText,
                data = (object?)null
            });
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "AI Execution Failed");
        return Results.Problem($"AI Error: {ex.Message}");
    }
});

#pragma warning restore SKEXP0060 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

app.Run();