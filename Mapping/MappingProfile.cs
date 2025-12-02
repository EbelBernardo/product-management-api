using AutoMapper;
using ProductManagement.DTOs;
using ProductManagement.Models;

namespace ProductManagement.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ProductRegisterDTO, Product>();
            CreateMap<Product, ProductResponseDTO>();

            CreateMap<CategoryRegisterDTO, Category>();
            CreateMap<Category, CategoryResponseDTO>();
        }
    }
}
