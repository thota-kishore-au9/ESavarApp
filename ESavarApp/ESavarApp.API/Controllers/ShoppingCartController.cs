using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESavarApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShoppingCartController : ControllerBase
    {
        private readonly IShoppingCartRepository _shoppingCartRepository;

        public ShoppingCartController(IShoppingCartRepository shoppingCartRepository) 
        {
            _shoppingCartRepository = shoppingCartRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery]FilteringRequest filteringRequest)
        {
            var carts = await _shoppingCartRepository.GetAllAsync(filteringRequest);

            if ( carts == null || carts.Count == 0)
            {
                return NotFound("No carts found");
            }

            return Ok(carts);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var cart = await _shoppingCartRepository.GetByIdAsync(id);

            if (cart == null)
            {
                return NotFound("No cart found with that id");
            }

            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] ShoppingCartCreateRequest shoppingCartCreateRequest)
        {
            if (ModelState.IsValid == false)
            {
                return NotFound();
            }
            else if (await _shoppingCartRepository.IsCartExistAsync(shoppingCartCreateRequest.ProductDescription))
            {
                return Conflict("Product with that description already exists");
            }

            var cart = await _shoppingCartRepository.AddAsync(shoppingCartCreateRequest);

            return Ok(cart);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] ShoppingCartUpdateRequest shoppingCartUpdateRequest)
        {
            var existingShoppingCart = await _shoppingCartRepository.GetByIdAsync(id);

            if (existingShoppingCart == null)
            {
                return NotFound();
            }

            var cart = await _shoppingCartRepository.UpdateAsync(id, shoppingCartUpdateRequest);

            if (cart == null)
            {
                return BadRequest("does not exists");
            }

            return Ok(cart);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync([FromRoute] int id, JsonPatchDocument<ShoppingCartUpdateRequest> shoppingCartUpdateRequest)
        {
            var existingShoppingCart = await _shoppingCartRepository.GetByIdAsync(id);

            if (existingShoppingCart == null)
            {
                return NotFound("carts not found");
            }

            var cart = await _shoppingCartRepository.PatchAsync(id, shoppingCartUpdateRequest);

            if (cart == null)
            {
                return NotFound("carts not found");
            }

            return Ok(cart);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            var existingShoppingCart = await _shoppingCartRepository.GetByIdAsync(id);

            if (existingShoppingCart == null)
            {
                return NotFound("carts not found");
            }

            await _shoppingCartRepository.DeleteAsync(id);

            return Ok("Deleted Successfully");
        }
    }
}
