namespace PMS.Domain.Entities;

// 字段
// Id
// 类型
// 整数（⾃增）
// 描述
// 系列唯⼀标识
// Name
//  BrandId
//  Description
//  CreatedAt
// 字符串（
// 20
// ）
// 整数
// 字符串（
// 100
// ）
// ⽇期时间
// 系列名称（唯⼀）
// 关联的品牌
//  ID
// 系列描述
// 系列创建时间

public class PaintSeries
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int BrandId { get; set; }
    public required string Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public PaintBrand Brand { get; set; } = null!;
}