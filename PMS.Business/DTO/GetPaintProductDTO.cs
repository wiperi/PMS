using System;
using PMS.Models.Entities;
using PMS.Models.Enums;
namespace PMS.Business.DTO;

public class GetPaintProductDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required decimal PricePerLitre { get; set; }
    public required PaintColor Color { get; set; }
    public required GlossLevel GlossLevel { get; set; }
    public required BaseType BaseType { get; set; }
    public required string Size { get; set; }
    public required int Stock { get; set; }
    public required ICollection<PaintProductStock> PaintProductStocks { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
