using System;

namespace PMS.Business.DTO;

public class CreatePaintProductDTO
{
    public required string Name { get; set; }
    public required int CategoryId { get; set; }
    public required int SeriesId { get; set; }
    public required decimal PricePerLitre { get; set; }
    public required string Color { get; set; }
    public required string GlossLevel { get; set; }
    public required string BaseType { get; set; }
    public required string Size { get; set; }
    public required int Stock { get; set; }
}
