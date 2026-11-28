using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Canducci.SelectList.Utils
{
    internal static class SelectListUtil
    {
        internal static async Task<List<T>> ToListAsync<T>(IQueryable<T> items)
        {
            if (!(items is IAsyncEnumerable<T> asyncItems))
            {
                throw new InvalidOperationException("The query provider does not support asynchronous enumeration.");
            }

            var results = new List<T>();
            await foreach (var item in asyncItems)
            {
                results.Add(item);
            }

            return results;
        }

        internal static IQueryable<SelectListProjection<TKey, TValue>> Project<T, TKey, TValue>(IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, string dataGroudField)
        {
            var item = Expression.Parameter(typeof(T), "item");
            var projectionType = typeof(SelectListProjection<TKey, TValue>);
            var bindings = new List<MemberBinding>
            {
                Expression.Bind(projectionType.GetProperty(nameof(SelectListProjection<TKey, TValue>.Value)), ReplaceParameter(id, item)),
                Expression.Bind(projectionType.GetProperty(nameof(SelectListProjection<TKey, TValue>.Text)), ReplaceParameter(text, item))
            };

            if (!string.IsNullOrEmpty(dataGroudField))
            {
                var groupValue = Expression.PropertyOrField(item, dataGroudField);
                var groupProperty = projectionType.GetProperty(nameof(SelectListProjection<TKey, TValue>.Group));
                bindings.Add(Expression.Bind(groupProperty, Expression.Convert(groupValue, typeof(object))));
            }

            var projection = Expression.MemberInit(Expression.New(projectionType), bindings);
            var selector = Expression.Lambda<Func<T, SelectListProjection<TKey, TValue>>>(projection, item);

            return items.Select(selector);
        }

        internal static Expression ReplaceParameter<T, TResult>(Expression<Func<T, TResult>> expression, ParameterExpression parameter)
        {
            return new ParameterReplaceVisitor(expression.Parameters[0], parameter).Visit(expression.Body);
        }

        internal sealed class ParameterReplaceVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _source;
            private readonly ParameterExpression _target;

            internal ParameterReplaceVisitor(ParameterExpression source, ParameterExpression target)
            {
                _source = source;
                _target = target;
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == _source ? _target : base.VisitParameter(node);
            }
        }

        internal sealed class SelectListProjection<TKey, TValue>
        {
            public SelectListProjection()
            {
            }

            public TKey Value { get; set; }

            public TValue Text { get; set; }

            public object Group { get; set; }
        }
    }
}
