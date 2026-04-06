using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface IOrderRepository : IGenericRepository <Order,OrderCreate,OrderUpdate,OrderResponse>
    {
      
    }
}
