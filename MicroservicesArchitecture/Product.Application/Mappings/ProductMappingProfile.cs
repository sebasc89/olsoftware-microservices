using AutoMapper;
using Product.Application.DTOs;

namespace Product.Application.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Domain.Entities.Product, ProductDto>()
                .ForMember(dest => dest.IsLowStock, opt => opt.MapFrom(src => src.IsLowStock()))
                .ForMember(dest => dest.ProfitMargin, opt => opt.MapFrom(src => src.GetProfitMargin()));

            CreateMap<Domain.Entities.Category, CategoryDto>();
            CreateMap<CreateProductDto, Commands.CreateProductCommand>();
            CreateMap<UpdateProductDto, Commands.UpdateProductCommand>();
        }
    }
}