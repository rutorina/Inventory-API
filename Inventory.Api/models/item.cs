using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Models;

[Index(nameof(Sku), IsUnique = true)]
public class Item
{
    public int Id { get; set; }
    public required string Name { get; set; }
    // citext: case-insensitive, so "C" and "c" count as the same sku
    [Column(TypeName = "citext")]
    public required string Sku { get; set; }
    public string Description { get; set; } = string.Empty;
}
