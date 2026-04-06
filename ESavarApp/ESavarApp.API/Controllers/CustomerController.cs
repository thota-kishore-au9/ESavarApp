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
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CustomerCreate customerCreate)
        {
            if (customerCreate == null)
            {
                return BadRequest("data cannot be null");
            }

            var customer = await _customerRepository.AddAsync(customerCreate);

            return Ok(customer);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery]FilteringRequest filteringRequest)
        {
            var customer = await _customerRepository.GetAllAsync(filteringRequest);

            if ( customer == null || customer.Count == 0)
            {
                return NotFound("Customers list is empty");
            }

            return Ok(customer);
        }

        [HttpGet("{id:int:min(1)}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound($"Customer with id {id} not found");
            }

            return Ok(customer);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound($"Customer with id {id} not found");
            }

            await _customerRepository.DeleteAsync(id);

            return Ok($"Customer with Id {id} Deleted Succesfully");
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] CustomerUpdate customerUpdate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Customer Data should not be null");
            }

            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound($"Customer with id {id} not found");
            }

            customer = await _customerRepository.UpdateAsync(id, customerUpdate);

            return Ok(customer);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync(int id, [FromBody] JsonPatchDocument<CustomerUpdate> customerUpdate)
        {
            if (customerUpdate == null)
            {
                return BadRequest("Customer Data should not be null");
            }

            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound($"Customer with id {id} not found");
            }

            customer = await _customerRepository.PatchAsync(id, customerUpdate);

            return Ok(customer);
        }
    }
}
