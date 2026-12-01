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
    }
}
