// A single build: id, timestamps and its items (BuildItem).
namespace KoraPc.Web.Models;

public class Build
{
    public Guid Id { get; set; }// GUID: 128-bit identifier (16 bytes, UUID equivalent)
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<BuildItem> Items { get; set; } = [];
}
