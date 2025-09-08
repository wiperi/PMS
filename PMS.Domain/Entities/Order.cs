namespace PMS.Domain.Entities;

// Id
// 类型
// 整数（⾃增）
// 描述
// 订单唯⼀标识
// CustomerId
//  TotalPrice
//  Status
//  OrderReference
//  CreatedAt
// 整数
// ⼩数
// 字符串（
// 20
// ）
// /
// 也可⽤
// Enum
// 字符串（
// 50
// ）
// ⽇期时间
// 关联的⽤⼾
//  ID
// 订单总价
// Pending / Confirmed
//  / Completed
// 唯⼀订单编号
// 订单提交时间

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = null!;
    public string OrderReference { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public User Customer { get; set; } = null!;
}