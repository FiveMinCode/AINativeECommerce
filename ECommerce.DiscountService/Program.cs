using ECommerce.DiscountService.Data;
using ECommerce.DiscountService.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DiscountDbContext>(options =>
    options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
// Auto-apply migrations and seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DiscountDbContext>();
    if (db.Database.GetPendingMigrations().Any())
    {
        db.Database.Migrate();
        SeedData(db);
    }
}
//}

app.MapGet("/api/discounts", async (DiscountDbContext db) =>
    await db.Discounts.ToListAsync());

app.MapGet("/api/discounts/{code}", async (DiscountDbContext db, string code) =>
    await db.Discounts.FirstOrDefaultAsync(d => d.Code == code)
        is Discount discount
        ? Results.Ok(discount)
        : Results.NotFound());

app.Run();

void SeedData(DiscountDbContext db)
{
    if (!db.Discounts.Any())
    {
        db.Discounts.AddRange(
            new Discount { Code = "SAVE10", Amount = 10, IsPercent = true },
            new Discount { Code = "20OFF", Amount = 20, IsPercent = false }
        );
        db.SaveChanges();
    }
}