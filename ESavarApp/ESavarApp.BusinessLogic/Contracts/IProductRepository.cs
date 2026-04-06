using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface IProductRepository : IGenericRepository<Product,ProductCreateRequest,ProductUpdateRequest,ProductResponse>
    {
        Task<bool> IsExistAsync(string ProductName);
    }
}
