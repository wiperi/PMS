namespace PMS.Business.DTO;

public class GetPaintProductStockDTO
{
    public int Id { get; set; }
    public int PaintProductId { get; set; }
    public int StockQuantity { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
