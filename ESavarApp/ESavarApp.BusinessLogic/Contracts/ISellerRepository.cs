using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface ISellerRepository : IGenericRepository<Seller, SellerCreate, SellerUpdate, SellerResponse>
    {
  
    }
}
