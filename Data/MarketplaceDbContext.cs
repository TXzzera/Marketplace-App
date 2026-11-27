
using Marketplace_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace_App.Data;

public class MarketplaceDbContext : DbContext
{
    public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
}
