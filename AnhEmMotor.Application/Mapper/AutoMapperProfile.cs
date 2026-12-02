using Application.Models.Common;
using Application.Models.Response;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Brand, MRes_Brand>().ReverseMap();
        CreateMap<Banner, MRes_Banner>().ReverseMap();
        CreateMap<ConversionTool, MRes_ConversionTool>().ReverseMap();
        CreateMap<Product, MRes_Product>()
            .ForMember(x => x.BrandObj, opt => opt.MapFrom(x => x.Brand == null
                ? null
                : new Res_CustomIdName
                {
                    Id = x.Brand.Id,
                    Name = x.Brand.Name
                }))
            .ReverseMap();
    }
}
