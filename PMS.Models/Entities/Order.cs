
namespace PMS.Models.Entities;

using PMS.Models.Enums;

public class Order
{
    public int Id { get; set; } // 订单唯一标识，自增
    public int CustomerId { get; set; } // 用户外键
    public required User Customer { get; set; } // 关联的用户
    public decimal TotalPrice { get; set; } // 订单总价
    public OrderStatus Status { get; set; } // 订单状态
    public required string OrderReference { get; set; } // 唯一订单编号，最大长度50
    public DateTime CreatedAt { get; set; } // 订单提交时间
    public required ICollection<PaintProduct> PaintProducts { get; set; } // 订单中的油漆产品
}