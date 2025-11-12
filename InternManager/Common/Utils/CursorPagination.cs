using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InternManager.Common.Utils
{
    public static class CursorPagination
    {
        public static async Task<CursorPaginationResponse<TEntity, TCursor>> CursorPaginationAsync<TEntity, TCursor>(
             this IQueryable<TEntity> query,
             Expression<Func<TEntity, TCursor>> cursorSelector,
             int limit,
             TCursor? next = default,
             TCursor? prev = default,            
             CancellationToken cancellationToken = default)
             where TCursor : IComparable<TCursor>
        
        {
            var compiledSelector = cursorSelector.Compile();

            if (next != null && !next.Equals(default(TCursor)))
                query = query.Where(BuildComparison(cursorSelector, next, isNext: true))
                             .OrderBy(cursorSelector);

            else if (prev != null && !prev.Equals(default(TCursor)))
            {
                query = query.Where(BuildComparison(cursorSelector, prev, isNext: false))
                             .OrderByDescending(cursorSelector);
            }
            else
            {
                query = query.OrderBy(cursorSelector);
            }

            var items = await query.Take(limit + 1).ToListAsync(cancellationToken);

            var hasMore = items.Count > limit;
            if (hasMore)
                items = items.Take(limit).ToList();

            if (prev != null && !prev.Equals(default(TCursor)))
                items.Reverse();

            TCursor? nextCursor = default;
            TCursor? prevCursor = default;

            if (items.Any())
            {
                nextCursor = (hasMore || (prev != null && !prev.Equals(default(TCursor))))
                    ? compiledSelector(items.Last())
                    : default;

                prevCursor = ((prev != null && !prev.Equals(default(TCursor)) && hasMore) ||
                              (next != null && !next.Equals(default(TCursor))))
                    ? compiledSelector(items.First())
                    : default;
            }

            return new CursorPaginationResponse<TEntity, TCursor>
            {
                Items = items,
                NextCursor = nextCursor,
                PrevCursor = prevCursor
            };
        }

        private static Expression<Func<TEntity, bool>> BuildComparison<TEntity, TCursor>(
            Expression<Func<TEntity, TCursor>> selector,
            TCursor value,
            bool isNext)
            where TCursor : IComparable<TCursor>
        {
            var parameter = selector.Parameters[0];
            var property = selector.Body;
            var constant = Expression.Constant(value, typeof(TCursor));

            var compareToMethod = typeof(TCursor).GetMethod("CompareTo", new[] { typeof(TCursor) });
            if (compareToMethod == null)
                throw new InvalidOperationException($"Type {typeof(TCursor).Name} không có.");

            var compareToCall = Expression.Call(property, compareToMethod, constant);
            var zero = Expression.Constant(0);

            var comparison = isNext
                ? Expression.GreaterThan(compareToCall, zero)
                : Expression.LessThan(compareToCall, zero);

            return Expression.Lambda<Func<TEntity, bool>>(comparison, parameter);
        }
    }  

    public class CursorPaginationResponse<Entity, Cursor>
    {
        public List<Entity> Items { get; set; } = new();
        public Cursor? NextCursor { get; set; } 
        public Cursor? PrevCursor { get; set; }
    }
}