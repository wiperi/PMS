namespace PMS.Models.Entities;

public class PaintBrand
{
    public int Id { get; set; } // 品牌唯一标识，自增
    public required string Name { get; set; } // 品牌名称（唯一），最大长度100
    public required string Description { get; set; } // 品牌描述，最大长度100
    public required ICollection<PaintSeries> PaintSeries { get; set; } = null!;
    public DateTime CreatedAt { get; set; } // 品牌创建时间
}