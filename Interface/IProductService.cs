using Crud_Operation_with_DTO_s.DTO.Request;
using Crud_Operation_with_DTO_s.DTO.Response;

namespace Crud_Operation_with_DTO_s.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProduct();

        Task<ProductResponseDto> GetProductById(int id);

        Task<ProductResponseDto> Add(ProductRequestDto productRequestDto);

        Task<ProductResponseDto> UpdateProduct(ProductRequestUpdateDto productRequestUpdateDto);

        Task<bool> DeleteProduct(int id);


    }
}
