using ECommerce.NotificationService.Consumers;

var builder = WebApplication.CreateBuilder(args);

// Register the RabbitMQ consumer as a hosted service
builder.Services.AddSingleton<RabbitMQConsumer>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RabbitMQConsumer>());

var app = builder.Build();

app.MapGet("/", () => "Notification Service is running.");

app.Run();