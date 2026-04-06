using ESavarApp.BusinessLogic.Implimentation;
using Microsoft.AspNetCore.JsonPatch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Contracts
{
    public interface IGenericRepository<TEntity, TCreateRequest, TUpdateRequest, TResponse>
        where TEntity : class
        where TUpdateRequest : class
        where TCreateRequest: class
    {
        Task<List<TEntity>> GetAllAsync(FilteringRequest filteringRequest);

        Task<TEntity> GetByIdAsync(int id);

        Task<TEntity> AddAsync(TCreateRequest tCreateRequest);

        Task<TEntity> UpdateAsync(int id, TUpdateRequest tUpdateRequest);

        Task DeleteAsync(int id);

        Task<TEntity> PatchAsync(int id, JsonPatchDocument<TUpdateRequest> tUpdateRequest);
    }
}
