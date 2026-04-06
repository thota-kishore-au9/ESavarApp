using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingCart = ESavarApp.Models.ShoppingCart;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface IShoppingCartRepository : IGenericRepository<ShoppingCart,ShoppingCartCreateRequest,ShoppingCartUpdateRequest,ShoppingCartResponse>
    {
        Task<bool> IsCartExistAsync(string ProductDescription);
    }
}
