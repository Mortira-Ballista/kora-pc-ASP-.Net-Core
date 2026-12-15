using System.ComponentModel.DataAnnotations;

namespace KoraPc.Web.Models;

public class ProductFormPage
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Select a category")]
    [Range(1, 10, ErrorMessage = "Category must be between 1 and 10")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Enter a name")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Name: 2 to 120 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a brand")]
    [StringLength(60, ErrorMessage = "Brand: max 60 characters")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Add a description")]
    [StringLength(500, ErrorMessage = "Description: max 500 characters")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 1_000_000, ErrorMessage = "Price must be greater than zero")]
    public decimal Price { get; set; }

    public bool InStock { get; set; } = true;

    [StringLength(20)]
    public string? Socket { get; set; }

    [StringLength(20)]
    public string? MemoryType { get; set; }

    [StringLength(20)]
    public string? FormFactor { get; set; }

    [StringLength(20)]
    public string? StorageType { get; set; }

    [Range(1, 5000, ErrorMessage = "Wattage must be between 1 and 5000 W")]
    public int? Wattage { get; set; }

    [Range(1, 5000, ErrorMessage = "Recommended PSU wattage must be between 1 and 5000 W")]
    public int? RecommendedPsuWattage { get; set; }

    [Range(1, 5000, ErrorMessage = "Power requirement must be between 1 and 5000 W")]
    public int? PowerRequirement { get; set; }

    public IFormFile? Photo { get; set; }

    public string? ExistingPhotoContentType { get; set; }

    public bool HasExistingPhoto => !string.IsNullOrWhiteSpace(ExistingPhotoContentType);

    public List<Category> Categories { get; set; } = [];
}
