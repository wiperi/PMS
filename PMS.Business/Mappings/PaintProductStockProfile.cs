using AutoMapper;
using PMS.Business.DTO;
using PMS.Models.Entities;

namespace PMS.Business.Mappings;

public class PaintProductStockProfile : Profile
{
    public PaintProductStockProfile()
    {
        CreateMap<PaintProductStock, GetPaintProductStockDTO>().ReverseMap();
        CreateMap<PaintProductStock, CreatePaintProductStockDTO>().ReverseMap();
    }
}