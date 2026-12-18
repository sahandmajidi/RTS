using System.Linq.Expressions;

namespace Entities.Common;

public static class QueryableExt
{
    public static IQueryable<TEntity> FilterById<TEntity>(this IQueryable<TEntity> items, int? id) where TEntity : class, IEntity
    {
        return items.Filter(id, i => i.Id == id!.Value);
    }

    public static TEntity? GetById<TEntity>(this IQueryable<TEntity> items, int? id) where TEntity : class, IEntity
    {
        return items.FirstOrDefault(i => i.Id == id!.Value);
    }
    
    public static IQueryable<TEntity> IgnoreById<TEntity>(this IQueryable<TEntity> items, int? id) where TEntity : class, IEntity
    {
        return items.Filter(id, i => i.Id != id!.Value);
    }

    public static TResult? GetById<TEntity, TResult>(this IQueryable<TEntity> set, int id, Expression<Func<TEntity, TResult>> selector) where TEntity : class, IEntity
    {
        return set.Where((Expression<Func<TEntity, bool>>)(i => i.Id == id)).Select(selector).FirstOrDefault();
    }

    public static TResult? GetById<TEntity, TResult>(this IQueryable<TEntity> set, int? id, Expression<Func<TEntity, TResult>> selector) where TEntity : class, IEntity
    {
        TResult? byId;
        if (id.HasValue)
            byId = set.Where((Expression<Func<TEntity, bool>>)(i => i.Id == id)).Select(selector).FirstOrDefault();
        else
            byId = default;
        return byId;
    }

    public static IQueryable<TEntity> SkipId<TEntity>(this IQueryable<TEntity> items, int? id)
        where TEntity : class, IEntity
    {
        return items.Filter(id, i => id!.Value < i.Id);
    }

    public static IQueryable<T> Filter<T, TS>(this IQueryable<T> items, TS? value,
        Expression<Func<T, bool>> predicate) where TS : struct
    {
        return !value.HasValue ? items : items.Where(predicate);
    }

    public static IQueryable<T> Filter<T>(this IQueryable<T> items, string value,
        Expression<Func<T, bool>> predicate)
    {
        return string.IsNullOrWhiteSpace(value) ? items : items.Where(predicate);
    }

    public static IQueryable<T> Page<T>(this IQueryable<T> items, int index, int size)
    {
        return items.Skip((index - 1) * size).Take(size);
    }

    public static IQueryable<TEntity> OrderByProperty<TEntity>(this IQueryable<TEntity> items, string propertyName,
        bool ascending = true)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            throw new ArgumentNullException(nameof(propertyName), "Property name cannot be null or empty.");

        var parameter = Expression.Parameter(typeof(TEntity), "x");
        var property = Expression.Property(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);

        var methodName = ascending ? "OrderBy" : "OrderByDescending";
        var methodCallExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            new Type[] { typeof(TEntity), property.Type },
            items.Expression,
            Expression.Quote(lambda)
        );

        return items.Provider.CreateQuery<TEntity>(methodCallExpression);
    }
}