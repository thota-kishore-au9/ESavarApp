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
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderService _orderService;

        public OrderController(IOrderRepository orderRepository, IOrderService service)
        {
            _orderRepository = orderRepository;
            _orderService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery]FilteringRequest filteringRequest)
        {
            var orders = await _orderRepository.GetAllAsync(filteringRequest);

            if (orders == null || orders.Count == 0)
            {
                return NotFound();
            }

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute]int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid order id");
            }

            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] OrderCreate orderCreate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdOrder = await _orderRepository.AddAsync(orderCreate);

            return Ok(createdOrder);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<IActionResult> UpdateAsync([FromBody] OrderUpdate orderUpdateRequest, [FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingOrder = await _orderRepository.GetByIdAsync(id);

            if (existingOrder == null)
            {
                return NotFound($"customer with Id {id} does not exist");
            }

            var updatedOrder = await _orderRepository.UpdateAsync(id, orderUpdateRequest);

            return Ok(updatedOrder);
        }

        [HttpPatch("{id:int:min(1)}")]
        public async Task<IActionResult> PatchAsync([FromBody] JsonPatchDocument<OrderUpdate> orderUpdateModel, [FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingOrder = await _orderRepository.GetByIdAsync(id);

            if (existingOrder == null)
            {
                return NotFound($"customer with Id {id} does not exist");
            }

            var updatedOrder = await _orderRepository.PatchAsync(id, orderUpdateModel);

            return Ok(updatedOrder);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            var customer = await _orderRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound($"customer with Id={id} does not exist");
            }

            await _orderRepository.DeleteAsync(id);

            return Ok($"customer with Id {id} deleted sucessfully");
        }
    }
}
