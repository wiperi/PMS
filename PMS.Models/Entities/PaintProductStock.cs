namespace PMS.Models.Entities;

public class PaintProductStock
{
    public int Id { get; set; }
    public int PaintProductId { get; set; }
    public PaintProduct PaintProduct { get; set; } = null!;
    public int StockQuantity { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}