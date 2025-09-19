using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using PMS.API.Interfaces;
using PMS.Business.DTO;
using PMS.Business.Helpers;
using PMS.Business.Interfaces;
using PMS.Models.Entities;

namespace PMS.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class PaintProductsController : ICRUDController<CreatePaintProductDTO, GetPaintProductDTO, IPaintProductService>
{
    public PaintProductsController(IPaintProductService service) : base(service)
    {
    }
}

