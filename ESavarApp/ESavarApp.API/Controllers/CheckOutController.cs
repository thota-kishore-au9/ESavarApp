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
    public class CheckOutController : ControllerBase
    {
        private readonly ICheckOutRepository _checkOutRepository;

        public CheckOutController(ICheckOutRepository checkOutRepository)
        {
            _checkOutRepository = checkOutRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] FilteringRequest filteringRequest)
        {
            var checkouts = await _checkOutRepository.GetAllAsync(filteringRequest);

            if (checkouts == null || checkouts.Count == 0)
            {
                return NotFound("No data found");
            }

            return Ok(checkouts);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var checkout = await _checkOutRepository.GetByIdAsync(id);

            if (checkout == null)
            {
                return NotFound("Invalid id");
            }

            return Ok(checkout);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CheckOutCreateRequest checkOutCreateRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var checkout = await _checkOutRepository.AddAsync(checkOutCreateRequest);

            return Ok(checkout);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] CheckOutUpdateRequest checkOutUpdateRequest)
        {
            var existingCheckOut = await _checkOutRepository.GetByIdAsync(id);

            if (existingCheckOut == null)
            {
                return NotFound("invalid id");
            }

            var checkout = await _checkOutRepository.UpdateAsync(id, checkOutUpdateRequest);

            if (checkout == null)
            {
                return BadRequest("Enter valid id");
            }

            return Ok(checkout);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync([FromRoute] int id, [FromBody] JsonPatchDocument<CheckOutUpdateRequest> updateRequest)
        {
            var checkout = await _checkOutRepository.PatchAsync(id, updateRequest); ;

            if (checkout == null)
            {
                return BadRequest("Enter valid id");
            }

            return Ok(checkout);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            var existingCheckout = await _checkOutRepository.GetByIdAsync(id);

            if (existingCheckout == null)
            {
                return NotFound();
            }

            await _checkOutRepository.DeleteAsync(id);

            return Ok("Deleted Successfully");
        }
    }
}