using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using QuVian.SharedLibrary.Filters.Essentials;
using QuVian.SharedLibrary.Repositories.Interfaces;

namespace QuVian.SharedLibrary.Repositories.Specifications;


/// <summary>
///     Class Specification.
/// </summary>
/// <typeparam name="TEntity">The type of the t entity.</typeparam>
[SuppressMessage("Design", "CA1002:Do not expose generic lists")]
public class Specification<TEntity> : ISpecification<TEntity> where TEntity  : class, IEntity

{
    /// <summary>
    ///     Gets the filters.
    /// </summary>
    /// <value>The filters.</value>

    public List<Filter>? Filters { get; private set; }

    /// <summary>
    ///     Gets the sortFields.
    /// </summary>
    /// <value>The sortFields.</value>
    public List<Sorting>? SortFields { get; private set; }

    /// <summary>
    ///     Gets the include expressions.
    /// </summary>
    /// <value>The include expressions.</value>

    public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = new();

    /// <summary>
    ///     Gets the order by expression.
    /// </summary>
    /// <value>The order by expression.</value>

    public Expression<Func<TEntity, object>>? OrderByExpression { get; private set; }

    /// <summary>
    ///     Gets the order by descending expression.
    /// </summary>
    /// <value>The order by descending expression.</value>

    public Expression<Func<TEntity, object>>? OrderByDescendingExpression { get; private set; }

    /// <summary>
    ///     Gets the where expression.
    /// </summary>
    /// <value>The where expression.</value>

    public Expression<Func<TEntity, bool>>? WhereExpression { get; private set; }

    /// <summary>
    ///     Gets the skip.
    /// </summary>
    /// <value>The skip.</value>

    public int? Skip { get; private set; }

    /// <summary>
    ///     Gets the take.
    /// </summary>
    /// <value>The take.</value>

    public int? Take { get; private set; }

    /// <summary>
    ///     Adds the include.
    /// </summary>
    /// <param name="includeExpression">The include expression.</param>
    public ISpecification<TEntity> AddInclude(Expression<Func<TEntity, object>> includeExpression)
    {
        IncludeExpressions.Add(includeExpression);
        return this;
    }

    /// <summary>
    ///     Adds the order by.
    /// </summary>
    /// <param name="orderByExpression">The order by expression.</param>
    public ISpecification<TEntity> AddOrderBy(
        Expression<Func<TEntity, object>> orderByExpression)
    {
        OrderByExpression = orderByExpression;
        return this;
    }

    /// <summary>
    ///     Adds the order by descending.
    /// </summary>
    /// <param name="orderByDescendingExpression">The order by descending expression.</param>
    public ISpecification<TEntity> AddOrderByDescending(
        Expression<Func<TEntity, object>> orderByDescendingExpression)
    {
        OrderByDescendingExpression = orderByDescendingExpression;
        return this;
    }

    /// <summary>
    ///     Adds the order by.
    /// </summary>
    /// <param name="whereExpression">The order by expression.</param>
    public ISpecification<TEntity> AddWhere(
        Expression<Func<TEntity, bool>> whereExpression)
    {
        WhereExpression = whereExpression;
        return this;
    }

    /// <summary>
    ///     Adds the filters.
    /// </summary>
    /// <param name="sortFields">The filters.</param>
    public ISpecification<TEntity> AddSortFields(
        List<Sorting> sortFields)
    {
        SortFields = sortFields;
        return this;
    }

    /// <summary>
    ///     Adds the filters.
    /// </summary>
    /// <param name="filters">The filters.</param>
    public ISpecification<TEntity> AddFilters(
        List<Filter> filters)
    {
        Filters = filters;
        return this;
    }

    /// <summary>
    ///     Adds the skip.
    /// </summary>
    /// <param name="skip">The skip.</param>
    public ISpecification<TEntity> AddSkip(int skip)
    {
        Skip = skip;
        return this;
    }

    /// <summary>
    ///     Adds the take.
    /// </summary>
    /// <param name="take">The take.</param>
    public ISpecification<TEntity> AddTake(int take)
    {
        Take = take;
        return this;
    }
}
