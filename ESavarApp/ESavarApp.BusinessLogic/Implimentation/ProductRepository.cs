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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class ProductRepository :
           GenericRepository<Product,ProductCreateRequest,ProductUpdateRequest,ProductResponse>,IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context,IMapper mapper, IOptions<ESavarAppSettings> settings,
            IPagination<Product> pagination, ICacheProvider cacheProvider) : base(context,mapper,settings,pagination,cacheProvider, CacheKeys.Product)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(string ProductName)
        {
            return await _context.products.AnyAsync(product => product.ProductName.ToLower() == ProductName.ToLower());
        }
    }
}
