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
using System.Linq.Dynamic.Core;
using Microsoft.Extensions.Caching.Memory;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class OrderRepository 
        : GenericRepository<Order,OrderCreate,OrderUpdate,OrderResponse>, IOrderRepository
    {
        public OrderRepository(AppDbContext context, IMapper mapper, IOptions<ESavarAppSettings> settings,
            IPagination<Order> pagination, ICacheProvider cacheProvider) : base(context,mapper,settings,pagination,cacheProvider, CacheKeys.Order)
        {
        
        }
    }
}
