using AutoMapper;
using ESavarApp.BusinessLogic.Caching;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.BusinessLogic.Settings;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Implimentation
{
    public class CheckOutRepository 
        : GenericRepository<CheckOutDB,CheckOutCreateRequest,CheckOutUpdateRequest,CheckOutResponse>, ICheckOutRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPagination<CheckOutDB> _pagination;
        private readonly ESavarAppSettings _settings;

        public CheckOutRepository(AppDbContext context,IMapper mapper, IOptions<ESavarAppSettings> settings,
            IPagination<CheckOutDB> pagination, ICacheProvider cacheProvider) : base(context,mapper,settings,pagination,cacheProvider, CacheKeys.CheckOut)
        {
            _context = context;
            _mapper = mapper;
            _pagination = pagination;
            _settings = settings.Value;
        }

        public override async Task<List<CheckOutDB>> GetAllAsync(FilteringRequest filteringRequest)
        {
            IQueryable<CheckOutDB> query = _context.CheckOuts
                .Include(c => c.BillingInfo)
                .Include(c => c.ShippingInfo)
                .Include(c => c.PaymentInfo);

            string[] filterFields = _settings.FilterFields["CheckOut"].ToArray();
            query = _pagination.ApplyFiltering(query, filteringRequest.SearchTerm, filterFields);

            string defaultSort = _settings.DefaultSortFields["CheckOut"];
            query = _pagination.ApplySorting(query, filteringRequest.SortBy, defaultSort);

            query = _pagination.ApplyPaging(query, filteringRequest.PageNumber, filteringRequest.PageSize);

            var result = await query.ToListAsync();

            return result;
        }

        public override async Task<CheckOutDB?> GetByIdAsync(int id)
        {
            return await GetCachedItemAsync(
                id,
                _context.CheckOuts,
                async () => await _context.CheckOuts
                    .Include(c => c.BillingInfo)
                    .Include(c => c.ShippingInfo)
                    .Include(c => c.PaymentInfo)
                    .FirstOrDefaultAsync(c => c.Id == id)
            );
        }

        public override async Task<CheckOutDB> UpdateAsync(int id, CheckOutUpdateRequest updateDto)
        {
            var checkout = await _context.CheckOuts
                .Include(c => c.BillingInfo)
                .Include(c => c.ShippingInfo)
                .Include(c => c.PaymentInfo)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (checkout == null)
            {
                return null;
            }

            if (updateDto.BillingInfo != null && checkout.BillingInfo != null)
                updateDto.BillingInfo.Id = checkout.BillingInfo.Id;
            _context.Entry(checkout.BillingInfo).CurrentValues.SetValues(updateDto.BillingInfo);

            if (updateDto.ShippingInfo != null && checkout.ShippingInfo != null)
                updateDto.ShippingInfo.Id = checkout.ShippingInfo.Id;
            _context.Entry(checkout.ShippingInfo).CurrentValues.SetValues(updateDto.ShippingInfo);

            if (updateDto.PaymentInfo != null && checkout.PaymentInfo != null)
                updateDto.PaymentInfo.Id = checkout.PaymentInfo.Id;
            _context.Entry(checkout.PaymentInfo).CurrentValues.SetValues(updateDto.PaymentInfo);

            await _context.SaveChangesAsync();
            await _cache.ClearAsync();

            return checkout;
        }

        public  async Task<CheckOutDB> PatchAsync(int id,JsonPatchDocument<CheckOutDB> checkOutCreateRequest)
        {
            var checkout = await _context.CheckOuts.Include(checkout => checkout.BillingInfo)
                                                  .Include(checkout => checkout.ShippingInfo)
                                                  .Include(checkout => checkout.PaymentInfo)
                                                  .FirstOrDefaultAsync(checkout => checkout.Id == id);

            if(checkout == null)
            {
                return null;
            }

            checkOutCreateRequest.ApplyTo(checkout);
            await _context.SaveChangesAsync();
            ClearItemCache(id);

            return checkout;
        }

        public override async Task DeleteAsync(int id)
        {
            var checkout = await _context.CheckOuts.Include(checkout => checkout.BillingInfo)
                                                  .Include(checkout => checkout.ShippingInfo)
                                                  .Include(checkout => checkout.PaymentInfo)
                                                  .FirstOrDefaultAsync(checkout => checkout.Id == id);

            if(checkout == null)
            {
                return;
            }

            if (checkout.BillingInfoId != 0)
            {
                var billing = await _context.Set<BillingInfo>().FindAsync(checkout.BillingInfoId);
                if (billing != null) _context.Set<BillingInfo>().Remove(billing);
            }
            if (checkout.ShippingInfoId != 0)
            {
                var shipping = await _context.Set<ShippingInfo>().FindAsync(checkout.ShippingInfoId);
                if (shipping != null) _context.Set<ShippingInfo>().Remove(shipping);
            }
            if (checkout.PaymentInfoId != 0)
            {
                var payment = await _context.Set<PaymentInfo>().FindAsync(checkout.PaymentInfoId);
                if (payment != null) _context.Set<PaymentInfo>().Remove(payment);
            }

            var trackedCheckout = await _context.CheckOuts.FindAsync(id);
            if (trackedCheckout != null) _context.CheckOuts.Remove(trackedCheckout);

            await _context.SaveChangesAsync();

            ClearItemCache(id);
        }
    }
}
