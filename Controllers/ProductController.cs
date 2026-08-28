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
        public IActionResult Getall()
        {
            var prod = _productService.GetAllProduct();
            return Ok(prod);
        }
    }
}
