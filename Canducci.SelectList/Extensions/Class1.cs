using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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


        public static SL ToSelectList<T, TKey, TValue>(this IQueryable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, TKey selectValue = null, string dataGroudField = null)
        {
        }

        public static MS ToMultiSelectList<T, TKey, TValue>(this IEnumerable<T> items, Expression<Func<T, TKey>> id, Expression<Func<T, TValue>> text, TKey selectValue = null, string dataGroudField = null)
        {
        }
    }
}
