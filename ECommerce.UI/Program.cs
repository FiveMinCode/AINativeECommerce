using ECommerce.UI.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HttpClient configured to talk to the API Gateway
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        // This URL comes from our docker-compose.yml environment variable
        BaseAddress = new Uri(builder.Configuration["ApiGatewayUrl"] ?? "http://localhost:8080")
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// app.UseHttpsRedirection(); // We disable this inside Docker
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();