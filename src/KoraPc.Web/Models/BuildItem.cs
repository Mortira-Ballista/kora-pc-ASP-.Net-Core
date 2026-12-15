// Join between a build and the products used in it
namespace KoraPc.Web.Models;

public class BuildItem
{
    public int Id { get; set; }
    public Guid BuildId { get; set; }
    public int CategoryId { get; set; }
    public int ProductId { get; set; }
    public Build Build { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public Category Category { get; set; } = null!;
}