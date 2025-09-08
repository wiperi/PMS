namespace PMS.Domain.Entities;

// 字段
// Id
// 类型
// 整数（⾃增）
// 描述
// 品牌唯⼀标识
// Name
//  Description
//  CreatedAt
// 字符串（
// 100
// ）
// 字符串（
// 100
// ）
// ⽇期时间
// 品牌名称（唯⼀）
// 品牌描述
// 品牌创建时间
public class PaintBrand
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public required string Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}