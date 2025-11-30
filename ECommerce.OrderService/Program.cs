using ECommerce.OrderService.Data;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add DB Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention()); ;

// Add RabbitMQ Publisher
builder.Services.AddSingleton<IMessageProducer, RabbitMQProducer>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
// Auto-apply migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    if (db.Database.GetPendingMigrations().Any())
    {
        db.Database.Migrate();
        SeedData(db);
    }
}
//}

app.MapGet("/api/orders", async (OrderDbContext db) =>
    await db.Orders.Include(o => o.Items).ToListAsync());

app.MapGet("/api/orders/summary", async (OrderDbContext db) =>
{
    var summary = new
    {
        TotalOrders = await db.Orders.CountAsync(),
        TotalRevenue = await db.Orders.SumAsync(o => o.TotalPrice),
        // Add more summary data as needed
    };
    return Results.Ok(summary);
});

app.MapPost("/api/orders", async (OrderDbContext db, Order order, IMessageProducer messageProducer) =>
{
    // Simple order total calculation
    order.TotalPrice = order.Items.Sum(item => item.Price * item.Quantity);
    order.OrderDate = DateTime.UtcNow;

    db.Orders.Add(order);
    await db.SaveChangesAsync();

    // Publish event to RabbitMQ
    var message = JsonSerializer.Serialize(new { OrderId = order.Id, Total = order.TotalPrice });
    messageProducer.SendMessage("order-placed-queue", message);

    return Results.Created($"/api/orders/{order.Id}", order);
});

app.Run();

void SeedData(OrderDbContext db)
{
    if (!db.Orders.Any())
    {
        var orders = new List<Order>
            {
                new Order
                {
                    OrderDate = DateTime.UtcNow.AddDays(-2),
                    TotalPrice = 149.49M,
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 1, ProductName = "AI-Powered Toaster", Price = 99.99M, Quantity = 1 },
                        new OrderItem { ProductId = 2, ProductName = "Smart Mug 2", Price = 49.50M, Quantity = 1 }
                    }
                },
                new Order
                {
                    OrderDate = DateTime.UtcNow.AddHours(-4),
                    TotalPrice = 2499.99M,
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 3, ProductName = "Quantum Laptop", Price = 2499.99M, Quantity = 1 }
                    }
                },
                new Order
                {
                    OrderDate = DateTime.UtcNow,
                    TotalPrice = 199.98M,
                    Items = new List<OrderItem>
                    {
                        new OrderItem { ProductId = 1, ProductName = "AI-Powered Toaster", Price = 99.99M, Quantity = 2 }
                    }
                }
            };
        db.Orders.AddRange(orders);
        db.SaveChanges();
    }
}