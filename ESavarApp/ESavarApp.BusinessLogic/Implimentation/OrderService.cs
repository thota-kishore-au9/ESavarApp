using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _orderRepository.GetByIdAsync(id);
        }
    }
}
