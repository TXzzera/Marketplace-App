using Marketplace_App.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Marketplace_App.Data;
public class MarketplaceDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
}
