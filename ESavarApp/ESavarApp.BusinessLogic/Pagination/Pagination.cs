using ESavarApp.BusinessLogic.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace ESavarApp.BusinessLogic.Pagination
{
    public class Pagination<T> : IPagination<T> where T : class
    {
        private readonly ESavarAppSettings _settings;

        public Pagination(IOptions<ESavarAppSettings> settings)
        {
            _settings = settings.Value;
        }

        public IQueryable<T> ApplyFiltering(IQueryable<T> query, string? searchTerm, params string[] fields)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) || fields.Length == 0)
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? final = null;

            var efFunctions = Expression.Property(
                null,
                typeof(EF).GetProperty(nameof(EF.Functions))!
            );

            foreach (var field in fields)
            {
                if (!IsValidPropertyChain(typeof(T), field))
                    continue;

                Expression property = parameter;

                foreach (var part in field.Split('.'))
                    property = Expression.PropertyOrField(property, part);

                if (property.Type != typeof(string))
                    continue;

                var notNull = Expression.NotEqual(property, Expression.Constant(null));
                var pattern = Expression.Constant($"%{searchTerm}%");

                var likeMethod = typeof(DbFunctionsExtensions).GetMethod(
                    nameof(DbFunctionsExtensions.Like),
                    new[] { typeof(DbFunctions), typeof(string), typeof(string) }
                );

                var like = Expression.Call(likeMethod!, efFunctions, property, pattern);
                var condition = Expression.AndAlso(notNull, like);

                final = final == null ? condition : Expression.OrElse(final, condition);
            }

            if (final == null)
                return query;

            var lambda = Expression.Lambda<Func<T, bool>>(final, parameter);
            return query.Where(lambda);
        }

        public IQueryable<T> ApplySorting(IQueryable<T> query, string? sortBy, string defaultSortField)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
                return query.OrderBy(defaultSortField);

            var orders = new List<string>();

            foreach (var part in sortBy.Split(','))
            {
                string field = part.Trim();
                string direction = "ascending";

                if (field.StartsWith("-"))
                {
                    direction = "descending";
                    field = field.Substring(1);
                }

                if (!IsValidPropertyChain(typeof(T), field))
                    continue;

                orders.Add($"{field} {direction}");
            }

            if (orders.Count == 0)
                return query.OrderBy(defaultSortField);

            return query.OrderBy(string.Join(",", orders));
        }

        public IQueryable<TEntity> ApplySorting<TEntity>( IQueryable<TEntity> query,string? sortBy,Dictionary<string, string> sortFields)
            where TEntity : class
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                string defaultField = sortFields.ContainsKey("Default")
                    ? sortFields["Default"]
                    : sortFields.Values.First();

                return query.OrderBy(defaultField);
            }

            var orders = new List<string>();

            foreach (var raw in sortBy.Split(','))
            {
                string field = raw.Trim();
                bool desc = field.StartsWith("-");
                field = field.TrimStart('-');

                if (!sortFields.ContainsKey(field))
                    continue;

                string mappedField = sortFields[field]; 
                string direction = desc ? "descending" : "ascending";

                orders.Add($"{mappedField} {direction}");
            }

            if (orders.Count == 0)
            {
                string defaultField = sortFields.ContainsKey("Default")
                    ? sortFields["Default"]
                    : sortFields.Values.First();

                return query.OrderBy(defaultField);
            }

            return query.OrderBy(string.Join(",", orders));
        }

        public IQueryable<T> ApplyPaging(IQueryable<T> query, int? pageNumber, int? pageSize)
        {
            int page = pageNumber ?? _settings.Paging.DefaultPageNumber;
            int size = pageSize ?? _settings.Paging.DefaultPageSize;

            if (size > _settings.Paging.MaxPageSize)
                size = _settings.Paging.MaxPageSize;

            return query.Skip((page - 1) * size).Take(size);
        }

        private bool IsValidPropertyChain(Type type, string path)
        {
            foreach (var part in path.Split('.'))
            {
                var prop = type.GetProperty(part);
                if (prop == null)
                    return false;

                type = prop.PropertyType;
            }
            return true;
        }
    }
}
