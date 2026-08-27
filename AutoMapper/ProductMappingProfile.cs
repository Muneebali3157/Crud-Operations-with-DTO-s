using AutoMapper;
using Crud_Operation_with_DTO_s.DTO.Request;
using Crud_Operation_with_DTO_s.DTO.Response;
using Crud_Operation_with_DTO_s.Models;

namespace Crud_Operation_with_DTO_s.AutoMapper
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile() {
            //here we pass data grom product to prod response to show dadat to user 

            CreateMap<Product, ProductResponseDto>();
            //here we get data from prod req and gave to prod to save in db
            CreateMap<ProductRequestDto, Product>();

            //here w eget data from client in productupdate dto and gave to product to update in db
            CreateMap<ProductRequestUpdateDto, Product>();
        }
    }
}
