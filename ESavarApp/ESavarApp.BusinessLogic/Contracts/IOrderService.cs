using ESavarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface IOrderService
    {
        Task<Order?> GetByIdAsync(int id);
    }
}
