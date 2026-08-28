using Crud_Operation_with_DTO_s.DTO.Request;
using Crud_Operation_with_DTO_s.DTO.Response;
using Crud_Operation_with_DTO_s.Interface;
using Microsoft.EntityFrameworkCore;

namespace Crud_Operation_with_DTO_s.Services
{
    public class ProductServices : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductServices(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> Add(ProductRequestDto productRequestDto)
        {
            var prod = new Models.Product
            {
                Name = productRequestDto.Name,
                Description = productRequestDto.Description
            };
            await _context.Product.AddAsync(prod);
            await _context.SaveChangesAsync();
            return new ProductResponseDto
            {
                Id = prod.Id,
                Name = prod.Name,
                Description = prod.Description
            };
        }
           

        public async Task<bool> DeleteProduct(int id)
        {
           var prod= await _context.Product.FindAsync(id);
            if(prod == null)
            {
                return false;
            }
            _context.Product.Remove(prod);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<ProductResponseDto>> GetAllProduct()
        {
           return await _context.Product.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            }).ToListAsync();
        }
        public async Task<ProductResponseDto> GetProductById(int id)
        {
           var prod=await _context.Product.FindAsync(id);
            if (prod == null)
            {
                return null;
            }
            return new ProductResponseDto
            {
                Id = prod.Id,
                Name = prod.Name,
                Description = prod.Description
            };
        }
        public async Task<ProductResponseDto> UpdateProduct(ProductRequestUpdateDto productRequestUpdateDto)
        {
            var prod= await _context.Product.FindAsync(productRequestUpdateDto.Id);
            if(prod == null)
            {
                return null;
            }
            prod.Name = productRequestUpdateDto.Name;
            prod.Description = productRequestUpdateDto.Description;
            await _context.SaveChangesAsync();
            return new ProductResponseDto
            {
                Id = prod.Id,
                Name = prod.Name,
                Description = prod.Description
            };
        }

    }
}
