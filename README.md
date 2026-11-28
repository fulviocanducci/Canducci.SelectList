# Canducci.SelectList

Create ASP.NET Core `SelectList` and `MultiSelectList` instances from `IEnumerable<T>` or `IQueryable<T>` sources.

For an `IQueryable<T>`, pass expressions for the value and text fields. The extension adds a provider-translatable projection, so only those selected fields (and the optional group field) are requested from the database:

```csharp
var selectList = dbContext.Categories
    .ToSelectList(category => category.Id, category => category.Name);

var multiSelectList = dbContext.Categories
    .ToMultiSelectList(category => category.Id, category => category.Name);
```

The configured query provider translates the projection when the list is enumerated; the extension does not materialize the full source before projecting it.

For providers that support asynchronous query enumeration (such as Entity Framework Core), use the async extensions to execute and materialize the projected query asynchronously:

```csharp
var selectList = await dbContext.Categories
    .ToSelectListAsync(category => category.Id, category => category.Name);

var multiSelectList = await dbContext.Categories
    .ToMultiSelectListAsync(category => category.Id, category => category.Name);
```

These async methods are available only for `IQueryable<T>`. They throw `InvalidOperationException` if the configured provider does not support `IAsyncEnumerable<T>`.