namespace PMS.Domain.Entities;

// Id
// 类型
// 整数（⾃增）
// 描述
// 唯⼀标识
// PaintProductStockId
//  ChangeType
//  Quantity
//  ReferenceOrderId
//  TransactionDate
// 整数
// Enum
// 整数
// 整数
// ⽇期时间
// 关联
//  PaintProductStock
//  (In, Out, Adjustment)
// 变更数量，⼊库为正值，出库为负值
// 如果是销售出库，关联
//  Orders
// 变更时间

public class StockTransaction
{
    public int Id { get; set; }
    public int PaintProductStockId { get; set; }
    public string ChangeType { get; set; } = null!;
    public int Quantity { get; set; }
    public int? ReferenceOrderId { get; set; }
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    // 导航属性
    public PaintProductStock PaintProductStock { get; set; } = null!;
    public Order? ReferenceOrder { get; set; }
}