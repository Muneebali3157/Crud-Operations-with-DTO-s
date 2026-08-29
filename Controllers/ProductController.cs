using Crud_Operation_with_DTO_s.DTO.Request;
using Crud_Operation_with_DTO_s.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud_Operation_with_DTO_s.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;

        }
        [HttpGet("GetallProduct")]
        public async Task<IActionResult> Getall()
        {
            var prod = await _productService.GetAllProduct();
            return Ok(prod);
        }
        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var prod = await _productService.GetProductById(id);
            if (prod == null)
            {
                return NotFound();
            }
            return Ok(prod);
        }
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct(ProductRequestDto productRequestDto)
        {
            var prod = await _productService.Add(productRequestDto);
            return CreatedAtAction(nameof(GetProductById), new { id = prod.Id }, prod);
        }
        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct(ProductRequestUpdateDto productRequestUpdateDto)
        {
            var prod = await _productService.UpdateProduct(productRequestUpdateDto);
            if (prod == null)
            {
                return NotFound();
            }
            return Ok(prod);
        }
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProduct(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
