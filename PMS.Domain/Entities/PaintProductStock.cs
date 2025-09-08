namespace PMS.Domain.Entities;

/*
字段
Id
类型
整数（⾃增）
描述
产品唯⼀标识
ProductId
 StockQuantity
 LastUpdatedAt
整数
整数
⽇期时间
关联
 Products
，指明该库
存属于哪个产品
当前库存数量
最后更新时间
*/

public class PaintProductStock
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int StockQuantity { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public PaintProduct Product { get; set; } = null!;
}