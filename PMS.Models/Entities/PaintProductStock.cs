using PMS.Models.Enums;

namespace PMS.Models.Entities;

public class PaintProductStock
{
    public int Id { get; set; }
    public PaintProduct Product { get; set; } = null!;
    public int StockQuantity { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}