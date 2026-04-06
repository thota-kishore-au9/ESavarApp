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
using Microsoft.Extensions.Caching.Memory;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class SellerRepository 
        : GenericRepository<Seller, SellerCreate, SellerUpdate ,SellerResponse>, ISellerRepository
    {
        public SellerRepository(AppDbContext context, IMapper mapper, IOptions<ESavarAppSettings> settings,
            IPagination<Seller> pagination, ICacheProvider cacheProvider) : base(context,mapper,settings,pagination,cacheProvider,CacheKeys.Seller)
        {
          
        }
    }
}
