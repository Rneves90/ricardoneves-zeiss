using AutoMapper;
using ProductManagement.Application.Products.Commands.Create;
using ProductManagement.Application.Products.Commands.Update;
using ProductManagement.Application.Products.Queries;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Products;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<CreateProductRequestDto, Product>(MemberList.None);
        CreateMap<Product, CreateProductResponseDto>(MemberList.None);

        CreateMap<UpdateProductRequestDto, Product>(MemberList.None)
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<Product, GetProductDto>(MemberList.None);
    }
}
