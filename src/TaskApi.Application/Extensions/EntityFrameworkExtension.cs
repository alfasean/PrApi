using LinqKit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace TaskApi.Application.Extensions;

public static class EntityFrameworkExtension
{
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition,
        Expression<Func<T, bool>> predicate)
    {
        return condition ? query.Where(predicate) : query;
    }


    public static Expression<Func<T, bool>> OrLike<T>(this ExpressionStarter<T> predicateBuilder,
        Expression<Func<T, string?>> propertySelector, string term)
    {
        var parameter = propertySelector.Parameters[0];
        var member = propertySelector.Body;
        var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
        var propertyToLower = Expression.Call(member, toLowerMethod);
        var likeMethod =
            typeof(DbFunctionsExtensions).GetMethod("Like", [typeof(DbFunctions), typeof(string), typeof(string)]);
        var likeExpression = Expression.Call(likeMethod, Expression.Constant(EF.Functions), propertyToLower,
            Expression.Constant(term));
        var nullCheckExpression = Expression.NotEqual(member, Expression.Constant(null));
        var combinedExpression = Expression.AndAlso(nullCheckExpression, likeExpression);
        var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);

        return predicateBuilder.Or(lambda);
    }
}