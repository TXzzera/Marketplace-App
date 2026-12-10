using System.ComponentModel.DataAnnotations;
namespace Marketplace_App.Models;

public class Product
{
    public int Id { get; set; }

    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 9999999, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    public ProductCategory Category { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string SellerId { get; set; } = string.Empty;

    public ApplicationUser Seller { get; set; } = null!;
    public ProductStatus Status { get; set; } = ProductStatus.Pending;
    public string? ImagePath { get; set; }
}