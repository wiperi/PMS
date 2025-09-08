using PMS.Domain.Enums;

namespace PMS.Domain.Entities;

// 字段
// Id
//  Name
// 类型
// 整数（⾃增）
// 字符串（
// 20
// ）
// 描述
// 产品唯⼀标识
// 产品名称
// CategoryId
//  SeriesId
//  PricePerLitre
//  Color
//  GlossLevel
//  BaseType
//  Size
//  Stock
//  CreatedAt
// 整数
// 整数
// ⼩数
// Enum
//  Enum
//  Enum
// 字符串（
// 50
// ）
// 整数
// ⽇期时间
// 关联的类别
//  ID
// 关联的系列
//  ID
// 每升价格
// 可选颜⾊
//  (
// ⾃⾏定义种类
// )
// 光泽度
//   (
// ⾃⾏定义种类
// )
// 基底类型
//   (
// ⾃⾏定义种类
// )
// 可⽤尺⼨
// 当前库存量
// 产品创建时间

public class PaintProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CategoryId { get; set; }
    public int SeriesId { get; set; }
    public decimal PricePerLitre { get; set; }
    public PaintColor Color { get; set; }
    public GlossLevel GlossLevel { get; set; }
    public BaseType BaseType { get; set; }
    public string Size { get; set; } = null!;
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public PaintCategory Category { get; set; } = null!;
    public PaintSeries Series { get; set; } = null!;
}