using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using QuVian.SharedLibrary.Filters.Essentials;
using QuVian.SharedLibrary.Repositories.Interfaces;

namespace QuVian.SharedLibrary.Repositories.Specifications;

/// <summary>
/// Evaluates specifications to build LINQ queries.
/// </summary>
public static class SpecificationEvaluator
{
    public static IQueryable<TEntity> GetQuery<TEntity>(
        IQueryable<TEntity> inputQueryable,
        ISpecification<TEntity> specification)
        where TEntity : class, IEntity
    {
        Debug.Assert(specification != null, nameof(specification) + " != null");

        var queryable = inputQueryable;

        if (specification.Filters is { Count: > 0 })
        {
            var where = WhereBuilderExtension.GetExpression<TEntity>(specification.Filters);
            if (where is not null)
                queryable = queryable.Where(where);
        }

        if (specification.WhereExpression is not null)
        {
            queryable = queryable.Where(specification.WhereExpression);
        }

        queryable = specification.IncludeExpressions
            .Aggregate(queryable, (current, include) => current.Include(include));

        if (specification.SortFields?.Count > 0)
        {
            IOrderedQueryable<TEntity>? orderedQuery = null;

            foreach (var sorting in specification.SortFields)
            {
                var property = typeof(TEntity).GetProperty(sorting.SortField);
                if (property != null)
                {
                    orderedQuery = sorting.Direction == SortDirection.Descending
                        ? (orderedQuery != null
                            ? orderedQuery.ThenByDescending(e => property.GetValue(e, null))
                            : queryable.OrderByDescending(e => property.GetValue(e, null)))
                        : (orderedQuery != null
                            ? orderedQuery.ThenBy(e => property.GetValue(e, null))
                            : queryable.OrderBy(e => property.GetValue(e, null)));
                }
            }

            queryable = orderedQuery ?? queryable;
        }

        if (specification.OrderByExpression is not null)
        {
            queryable = queryable.OrderBy(specification.OrderByExpression);
        }
        else if (specification.OrderByDescendingExpression is not null)
        {
            queryable = queryable.OrderByDescending(specification.OrderByDescendingExpression);
        }

        if (specification.Skip is not null)
        {
            queryable = queryable.Skip(specification.Skip.Value);
        }

        if (specification.Take is not null && specification.Take > 0)
        {
            queryable = queryable.Take(specification.Take.Value);
        }

        return queryable;
    }
}
