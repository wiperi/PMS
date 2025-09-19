namespace PMS.Models.Entities;

public class PaintSeries
{
    public int Id { get; set; } // 系列唯一标识，自增
    public required string Name { get; set; } // 系列名称（唯一），最大长度20
    public int BrandId { get; set; } // 品牌外键
    public required PaintBrand Brand { get; set; } // 关联的品牌
    public required string Description { get; set; } // 系列描述，最大长度100
    public DateTime CreatedAt { get; set; } // 系列创建时间
}