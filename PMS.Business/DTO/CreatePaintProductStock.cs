namespace PMS.Business.DTO;

public class CreatePaintProductStockDTO
{
    public int PaintProductId { get; set; }
    public int StockQuantity { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
