using AutoMapper;
using ESavarApp.BusinessLogic.Caching;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.BusinessLogic.Settings;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class GenericRepository<TEntity, TCreateRequest, TUpdateRequest, TResponse>
        : BaseCachedRepository<TEntity>, IGenericRepository<TEntity, TCreateRequest, TUpdateRequest, TResponse>
        where TEntity : class
        where TUpdateRequest : class
        where TCreateRequest : class
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ESavarAppSettings _settings;
        private readonly IPagination<TEntity> _pagination;

        public GenericRepository(AppDbContext context,IMapper mapper, IOptions<ESavarAppSettings> settings,IPagination<TEntity> pagination,
            ICacheProvider cacheProvider, string cacheKey) : base(cacheProvider, cacheKey)
        {
            _context = context;
            _mapper = mapper;
            _settings = settings.Value;
            _pagination = pagination;
        }

        public async Task<TEntity> AddAsync(TCreateRequest request)
        {
            var entity = _mapper.Map<TEntity>(request);
            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync();

            ClearCache();
            return entity;
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity != null)
            {
                _context.Remove(entity);
                await _context.SaveChangesAsync();
                ClearItemCache(id);
            }
        }

        public virtual async Task<TEntity?> GetByIdAsync(int id)
        {
            return await GetCachedItemAsync(
                id,
                _context.Set<TEntity>(),
                async () => await _context.Set<TEntity>()
                    .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id)
            );
        }

        public virtual async Task<List<TEntity>> GetAllAsync(FilteringRequest request)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();

            var filterFields = _settings.FilterFields[typeof(TEntity).Name];
            query = _pagination.ApplyFiltering(query, request.SearchTerm, filterFields.ToArray());

            query = _pagination.ApplySorting(query, request.SortBy, _settings.DefaultSortFields);

            query = _pagination.ApplyPaging(query, request.PageNumber, request.PageSize);

            return await GetAllCachedAsync(request, async () => await query.ToListAsync());
        }

        public  async Task<TEntity> PatchAsync(int id, JsonPatchDocument<TUpdateRequest> request)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                return null;
            }

            var dto = _mapper.Map<TUpdateRequest>(entity);
            request.ApplyTo(dto);

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
            ClearItemCache(id);

            return entity;
        }

        public virtual async Task<TEntity> UpdateAsync(int id, TUpdateRequest request)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                return null;
            }

            _mapper.Map(request, entity);
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            ClearItemCache(id);

            return entity;
        }
    }
}
