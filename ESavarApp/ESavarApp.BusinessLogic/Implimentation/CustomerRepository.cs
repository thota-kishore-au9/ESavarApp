using AutoMapper;
using Azure;
using ESavarApp.BusinessLogic.Caching;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.BusinessLogic.Settings;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class CustomerRepository
        : GenericRepository<Customer, CustomerCreate, CustomerUpdate, CustomerResponse>, ICustomerRepository
    {

        public CustomerRepository(AppDbContext context, IMapper mapper, IOptions<ESavarAppSettings> settings,
            IPagination<Customer> pagination, ICacheProvider cacheProvider) : base(context, mapper, settings, pagination, cacheProvider, CacheKeys.Customer)
        {

        }
    }
}
