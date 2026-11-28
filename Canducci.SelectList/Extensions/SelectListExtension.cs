using Canducci.SelectList.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MS = Microsoft.AspNetCore.Mvc.Rendering.MultiSelectList;
using SL = Microsoft.AspNetCore.Mvc.Rendering.SelectList;
namespace Canducci.SelectList.Extensions
{
    public static class SelectListExtension
    {
        public static SL ToSelectList<T>(this IEnumerable<T> items, string dataValueField, string dataTextField, object selectValue = null, string dataGroudField = null)
        {
            return new SL(items, dataValueField, dataTextField, selectValue, dataGroudField);
        }

        public static MS ToMultiSelectList<T>(this IEnumerable<T> items, string dataValueField, string dataTextField, IEnumerable selectValues = null, string dataGroudField = null)
        {
            return new MS(items, dataValueField, dataTextField, selectValues, dataGroudField);
        }


        public static SL ToSelectList<T, TKey, TValue>(this IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, object selectValue = null, string dataGroudField = null)
        {
            var projectedItems = SelectListUtil.Project(items, id, text, dataGroudField);
            var groupField = string.IsNullOrEmpty(dataGroudField) ? null : nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Group);

            return new SL(projectedItems, nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Value), nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Text), selectValue, groupField);
        }

        public static MS ToMultiSelectList<T, TKey, TValue>(this IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, IEnumerable selectValues = null, string dataGroudField = null)
        {
            var projectedItems = SelectListUtil.Project(items, id, text, dataGroudField);
            var groupField = string.IsNullOrEmpty(dataGroudField) ? null : nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Group);

            return new MS(projectedItems, nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Value), nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Text), selectValues, groupField);
        }

        public static async Task<SL> ToSelectListAsync<T, TKey, TValue>(this IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, object selectValue = null, string dataGroudField = null)
        {
            var projectedItems = await SelectListUtil.ToListAsync(SelectListUtil.Project(items, id, text, dataGroudField)).ConfigureAwait(false);
            var groupField = string.IsNullOrEmpty(dataGroudField) ? null : nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Group);

            return new SL(projectedItems, nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Value), nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Text), selectValue, groupField);
        }

        public static async Task<MS> ToMultiSelectListAsync<T, TKey, TValue>(this IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, IEnumerable selectValues = null, string dataGroudField = null)
        {
            var projectedItems = await SelectListUtil.ToListAsync(SelectListUtil.Project(items, id, text, dataGroudField)).ConfigureAwait(false);
            var groupField = string.IsNullOrEmpty(dataGroudField) ? null : nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Group);

            return new MS(projectedItems, nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Value), nameof(SelectListUtil.SelectListProjection<TKey, TValue>.Text), selectValues, groupField);
        }
    }
}
