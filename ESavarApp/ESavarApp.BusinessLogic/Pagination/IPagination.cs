using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESavarApp.BusinessLogic.Pagination
{
    public interface IPagination<T> where T : class
    {
        IQueryable<T> ApplyFiltering(IQueryable<T> query, string? searchTerm, params string[] fields);

        IQueryable<T> ApplySorting(IQueryable<T> query, string? sortBy, string defaultSortField);

        IQueryable<T> ApplyPaging(IQueryable<T> query, int? pageNumber, int? pageSize);

        IQueryable<TEntity> ApplySorting<TEntity>(IQueryable<TEntity> query, string? sortBy, Dictionary<string, string> defaultSortField) where TEntity : class;
    }
}
