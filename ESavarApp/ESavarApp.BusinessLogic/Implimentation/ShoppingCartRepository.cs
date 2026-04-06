using AutoMapper;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.BusinessLogic.Settings;
using ESavarApp.BusinessLogic.Caching;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ShoppingCart = ESavarApp.Models.ShoppingCart;
using Microsoft.Extensions.Options;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class ShoppingCartRepository
        : GenericRepository<ShoppingCart,ShoppingCartCreateRequest,ShoppingCartUpdateRequest,ShoppingCartResponse>, IShoppingCartRepository
    {
        private readonly AppDbContext _context;

        public ShoppingCartRepository(AppDbContext context,
            IMapper mapper,IOptions<ESavarAppSettings> settings, IPagination<ShoppingCart> pagination, ICacheProvider cacheProvider
        ) : base(context,mapper,settings,pagination,cacheProvider, CacheKeys.ShoppingCart)
        {
            _context = context;
        }

        public async Task<bool> IsCartExistAsync(string productDescription)
        {
            return await _context.ShoppingCarts
                .AnyAsync(c => c.ProductDescription.ToLower() == productDescription.ToLower());
        }
    }
}
