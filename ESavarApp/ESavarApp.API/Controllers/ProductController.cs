using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ESavarApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository) 
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery]FilteringRequest filteringRequest)
        {
            var products = await _productRepository.GetAllAsync(filteringRequest);

            if (products == null ||products.Count == 0)
            {
                return NotFound("No Products Found");
            }

            return Ok(products);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound("Invalid id");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] ProductCreateRequest productCreateRequest)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            else if(await _productRepository.IsExistAsync(productCreateRequest.ProductName))
            {
                return Conflict("Product with this name already exists");
            }

            var product = await _productRepository.AddAsync(productCreateRequest);

            return Ok(product);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] ProductUpdateRequest productUpdateRequest)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);

            if(existingProduct == null)
            {
                return NotFound("Product not found");
            }

            var product = await _productRepository.UpdateAsync(id, productUpdateRequest);

            if (product == null)
            {
                return BadRequest("Product does not exists");
            }

            await _productRepository.UpdateAsync(id,productUpdateRequest);

            return Ok(product);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync([FromRoute] int id, [FromBody] JsonPatchDocument<ProductUpdateRequest> productUpdateModel)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            var product = await _productRepository.PatchAsync(id, productUpdateModel);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            return Ok(product);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return NotFound("Product not found");
            }

            await _productRepository.DeleteAsync(id);

            return Ok("Deleted Successfully");
        }
    }
}
