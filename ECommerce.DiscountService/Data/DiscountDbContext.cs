using ECommerce.DiscountService.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DiscountService.Data;

public class DiscountDbContext : DbContext
{
    public DiscountDbContext(DbContextOptions<DiscountDbContext> options) : base(options)
    {
    }

    public DbSet<Discount> Discounts { get; set; }
}