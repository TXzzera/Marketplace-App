
using System.ComponentModel.DataAnnotations;

namespace Marketplace_App.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public ProductCategory Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
