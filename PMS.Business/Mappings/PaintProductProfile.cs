using AutoMapper;
using PMS.Business.DTO;
using PMS.Models.Entities;

namespace PMS.Business.Mappings;

public class PaintProductProfile : Profile
{
    public PaintProductProfile()
    {
        CreateMap<PaintProduct, GetPaintProductDTO>().ReverseMap();
        CreateMap<PaintProduct, CreatePaintProductDTO>().ReverseMap();
    }
}