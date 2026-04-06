using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ESavarApp.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SellerController : Controller
    {
        private readonly ISellerRepository _sellerRepository;

        public SellerController(ISellerRepository sellerRepository)
        {
            _sellerRepository = sellerRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] SellerCreate sellerCreate)
        {
            if (sellerCreate == null)
            {
                return BadRequest("seller data cannot be null");
            }

            var seller = await _sellerRepository.AddAsync(sellerCreate);

            return Ok(seller);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery]FilteringRequest filteringRequest)
        {
            var sellers = await _sellerRepository.GetAllAsync(filteringRequest);

            if (sellers == null || sellers.Count == 0)
            {
                return NotFound("Sellers list is empty");
            }

            return Ok(sellers);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var seller = await _sellerRepository.GetByIdAsync(id);

            if (seller == null)
            {
                return NotFound($"Seller with Id: {id} Not Found");
            }

            return Ok(seller);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] SellerUpdate sellerUpdate)
        {
            var seller = await _sellerRepository.GetByIdAsync(id);

            if (seller == null)
            {
                return NotFound($"Seller with Id: {id} Not Found");
            }

            var updatedSeller = await _sellerRepository.UpdateAsync(id, sellerUpdate);

            return Ok(updatedSeller);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync(int id, JsonPatchDocument<SellerUpdate> sellerUpdateModel)
        {
            var seller = await _sellerRepository.GetByIdAsync(id);

            if (seller == null)
            {
                return NotFound($"Seller with Id: {id} Not Found");
            }

            var updatedSeller = await _sellerRepository.PatchAsync(id, sellerUpdateModel);

            return Ok(updatedSeller);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var seller = await _sellerRepository.GetByIdAsync(id);

            if (seller == null)
            {
                return NotFound($"Seller with Id: {id} Not Found");
            }

            await _sellerRepository.DeleteAsync(id);

            return Ok($"Seller with Id {id} deleted Succesfully");
        }
    }
}
