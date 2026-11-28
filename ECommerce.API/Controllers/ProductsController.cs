using ECommerce.API.Attributes;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService productService;

        public ProductsController( IProductService productService )
        {
            this.productService = productService;
        }

        // GET: api/Products ===> Get All Products
        [HttpGet]
        [RedisCashe(60)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>>GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        {
            var result = await productService.GetAllProductsAsync( queryParams, ct);
            return ToActionResult(result);
        }



        // GET: api/Products/5 ===> Get Product By Id
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto?>> GetProductById(int id, CancellationToken ct)
        {
            var result = await productService.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }

        // GET: api/Products/brands ===> Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var result = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(result);
        }

        // GET: api/Products/types ===> Get All Types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productService.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }

    }
}
