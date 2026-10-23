using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Refit;
using System.Runtime.InteropServices;
using WebStorePrototype.Server.Models.CRM_API.Data;
using WebStorePrototype.Server.Models.CRM_API.Data.Attributes;
using WebStorePrototype.Server.Models.CRM_API.QueryParams;
using WebStorePrototype.Server.Services.API.CRM;

namespace WebStorePrototype.Server.Controllers.CRM
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsAPIService _productService;
        public ProductsController(CRMSettings settings)
        {
            _productService = RestService.For<IProductsAPIService>(settings.Entrypoint);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] GetProductsQueryParams queryParams) {
            
            var result = await _productService.GetProducts(queryParams);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> PostProduct([FromQuery] PostProductQueryParams queryParams, [FromBody] ProductAttributes body)
        {
            var result = await _productService.PostProduct(queryParams, body);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<Product> GetProduct([FromRoute(Name = "id")] Int64 id)
        {
            Product product  = await _productService.GetProduct(id);
            return product;
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchProduct([FromRoute(Name = "id")] Int64 id, [FromBody] ProductAttributes body)
        {
            var result = await _productService.PatchProduct(id, body);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute(Name = "id")] Int64 id)
        {
            var result = await _productService.DeleteProduct(id);
            return Ok(result);
        }

        [HttpGet("sku/{product_sku}")]
        public async Task<Product> GetProductBySKU([FromRoute(Name = "product_sku")] String ProductSKU)
        {
            Product product = await _productService.GetProductBySKU(ProductSKU);
            return product;
        }

        [HttpPatch("sku/{product_sku}")]
        public async Task<IActionResult> PatchProductBySKU([FromRoute(Name = "product_sku")] String ProductSKU, [FromBody] ProductAttributes body)
        {
            var result = await _productService.PatchProductBySKU(ProductSKU, body);
            return Ok(result);
        }

        [HttpDelete("sku/{product_sku}")]
        public async Task<IActionResult> DeleteProductBySKU([FromRoute(Name = "product_sku")] String ProductSKU)
        {
            var result = await _productService.DeleteProductBySKU(ProductSKU);
            return Ok(result);
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetProductCategories()
        {
            var result = await _productService.GetProductCategories();
            return Ok(result);
        }
        
        [HttpPost("categories")]
        public async Task<IActionResult> PostProductCategory([FromQuery] PostProductCategoriesQueryParams queryParams, [FromBody] ProductCategoryAttributes body)
        {
            var result = await _productService.PostProductCategory(queryParams, body);
            return Ok(result);
        }
    }
}
