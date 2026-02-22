using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using QuVian.SharedLibrary.Filters.Essentials;

namespace QuVian.SharedLibrary.Repositories.Interfaces;

public interface ISpecification<TEntity> where TEntity : IEntity
{
    /// <summary>
    ///     Gets the filters.
    /// </summary>
    /// <value>The filters.</value>

    List<Filter>? Filters { get; }

    /// <summary>
    ///     Gets the sortFields.
    /// </summary>
    /// <value>The sortFields.</value>
    List<Sorting>? SortFields { get; }

    /// <summary>
    ///     Gets the include expressions.
    /// </summary>
    /// <value>The include expressions.</value>

    List<Expression<Func<TEntity, object>>> IncludeExpressions { get; }

    /// <summary>
    ///     Gets the order by expression.
    /// </summary>
    /// <value>The order by expression.</value>

    Expression<Func<TEntity, object>>? OrderByExpression { get; }

    /// <summary>
    ///     Gets the order by descending expression.
    /// </summary>
    /// <value>The order by descending expression.</value>

    Expression<Func<TEntity, object>>? OrderByDescendingExpression { get; }

    /// <summary>
    ///     Gets the where expression.
    /// </summary>
    /// <value>The where expression.</value>

    Expression<Func<TEntity, bool>>? WhereExpression { get; }

    /// <summary>
    ///     Gets the skip.
    /// </summary>
    /// <value>The skip.</value>

    int? Skip { get; }

    /// <summary>
    ///     Gets the take.
    /// </summary>
    /// <value>The take.</value>

    int? Take { get; }

    /// <summary>
    ///     Adds the include.
    /// </summary>
    /// <param name="includeExpression">The include expression.</param>
    ISpecification<TEntity> AddInclude(Expression<Func<TEntity, object>> includeExpression);

    /// <summary>
    ///     Adds the order by.
    /// </summary>
    /// <param name="orderByExpression">The order by expression.</param>
    ISpecification<TEntity> AddOrderBy(
        Expression<Func<TEntity, object>> orderByExpression);

    /// <summary>
    ///     Adds the order by descending.
    /// </summary>
    /// <param name="orderByDescendingExpression">The order by descending expression.</param>
    ISpecification<TEntity> AddOrderByDescending(
        Expression<Func<TEntity, object>> orderByDescendingExpression);

    /// <summary>
    ///     Adds the order by.
    /// </summary>
    /// <param name="whereExpression">The order by expression.</param>
    ISpecification<TEntity> AddWhere(
        Expression<Func<TEntity, bool>> whereExpression);

    /// <summary>
    ///     Adds the filters.
    /// </summary>
    /// <param name="sortFields">The filters.</param>
    ISpecification<TEntity> AddSortFields(
        List<Sorting> sortFields);

    /// <summary>
    ///     Adds the filters.
    /// </summary>
    /// <param name="filters">The filters.</param>
    ISpecification<TEntity> AddFilters(
        List<Filter> filters);

    /// <summary>
    ///     Adds the skip.
    /// </summary>
    /// <param name="skip">The skip.</param>
    ISpecification<TEntity> AddSkip(int skip);

    /// <summary>
    ///     Adds the take.
    /// </summary>
    /// <param name="take">The take.</param>
    ISpecification<TEntity> AddTake(int take);
}

