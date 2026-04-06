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
    public interface ICheckOutRepository : IGenericRepository<CheckOutDB,CheckOutCreateRequest,CheckOutUpdateRequest,CheckOutResponse>
    {
        Task<List<CheckOutDB>> GetAllAsync(FilteringRequest filteringRequest);

        Task<CheckOutDB?> GetByIdAsync(int id);

        Task<CheckOutDB> UpdateAsync(int id, CheckOutUpdateRequest checkOutUpdateRequest);

        Task<CheckOutDB> PatchAsync(int id, JsonPatchDocument<CheckOutDB> checkOutCreateRequest);

        Task DeleteAsync(int id);
    }
}
