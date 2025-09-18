using AutoMapper;
using BusinessObjects.Models;
using ProductWebAPI.Models.DTO;

namespace ProductWebAPI.Mapping
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<AddProductRequestDto, CosmeticInformation>().ReverseMap();
            CreateMap<UpdateProductRequestDto, CosmeticInformation>().ReverseMap();
            CreateMap<CosmeticInformation, ProductDto>().ReverseMap();
            CreateMap<CosmeticCategory , CategoryDto>().ReverseMap();
        }
    }
}
