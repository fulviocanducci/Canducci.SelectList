# Canducci.SelectList

[![NuGet version](https://img.shields.io/nuget/v/Canducci.SelectList)](https://www.nuget.org/packages/Canducci.SelectList)
[![NuGet downloads](https://img.shields.io/nuget/dt/Canducci.SelectList)](https://www.nuget.org/packages/Canducci.SelectList)

Extensions for creating ASP.NET Core `SelectList` and `MultiSelectList` instances from `IEnumerable<T>` and `IQueryable<T>`.

Extensões para criar instâncias ASP.NET Core `SelectList` e `MultiSelectList` a partir de `IEnumerable<T>` e `IQueryable<T>`.

## Installation / Instalação

Install the package and import the extensions in your controller:

Instale o pacote e importe as extensões no controller:

```powershell
dotnet add package Canducci.SelectList
```

```csharp
using Canducci.SelectList.Extensions;
```

## IQueryable queries and projection / Consultas IQueryable e projeção

For `IQueryable<T>` extensions, provide expressions for the value and text fields. The projection is added to the query before execution, allowing the configured provider (for example, Entity Framework Core) to translate only the required fields into SQL. For example, `category => category.Id` and `category => category.Name` produce a projection equivalent to `SELECT Id, Name` (the exact SQL and aliases depend on the provider).

Nas extensões de `IQueryable<T>`, informe expressões para os campos de valor e texto. A projeção é adicionada à consulta antes da execução, permitindo que o provider configurado (por exemplo, Entity Framework Core) traduza somente os campos necessários para SQL. Por exemplo, `category => category.Id` e `category => category.Name` resultam numa projeção equivalente a `SELECT Id, Name` (a SQL e os aliases exatos dependem do provider).

```csharp
var selectList = dbContext.Categories
    .ToSelectList(category => category.Id, category => category.Name);

var multiSelectList = dbContext.Categories
    .ToMultiSelectList(category => category.Id, category => category.Name);
```

The group field is optional. When provided, it is included in the projection as well:

O campo de agrupamento é opcional. Quando informado, também será incluído na projeção:

```csharp
var categories = dbContext.Categories.ToSelectList(
    category => category.Id,
    category => category.Name,
    selectValue: 3,
    dataGroudField: nameof(Category.Department));
```

## MVC controller and View / Controller MVC e View

This async example loads categories, stores the list in `ViewData`, and renders a Razor `<select>`. Replace `AppDbContext`, `Category`, and `ProductCreateViewModel` with your application's types.

Este exemplo assíncrono carrega as categorias, guarda a lista em `ViewData` e exibe um `<select>` Razor. Substitua `AppDbContext`, `Category` e `ProductCreateViewModel` pelos tipos da sua aplicação.

```csharp
using System.Linq;
using System.Threading.Tasks;
using Canducci.SelectList.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ProductsController : Controller
{
    private readonly AppDbContext _dbContext;

    public ProductsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Categories"] = await _dbContext.Categories
            .OrderBy(category => category.Name)
            .ToSelectListAsync(category => category.Id, category => category.Name);

        return View(new ProductCreateViewModel());
    }
}
```

In `Create.cshtml`, `asp-for` binds the field to the model and `asp-items` reads the options from `ViewData`. Make sure `_ViewImports.cshtml` enables the MVC Tag Helpers:

Na View `Create.cshtml`, `asp-for` conecta o campo ao model e `asp-items` lê as opções de `ViewData`. Garanta que `_ViewImports.cshtml` habilite os Tag Helpers do MVC:

```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

```cshtml
@model ProductCreateViewModel
@using System.Collections.Generic
@using Microsoft.AspNetCore.Mvc.Rendering

@{
    var categories = (IEnumerable<SelectListItem>)ViewData["Categories"]!;
}

<form asp-action="Create" method="post">
    <label asp-for="CategoryId"></label>
    <select asp-for="CategoryId" asp-items="categories">
        <option value="">-- Select a category / Selecione uma categoria --</option>
    </select>
    <span asp-validation-for="CategoryId"></span>

    <button type="submit">Save / Salvar</button>
</form>
```

To preselect an option, pass it as `selectValue`:

Para selecionar uma opção inicialmente, informe-a em `selectValue`:

```csharp
ViewData["Categories"] = await _dbContext.Categories
    .ToSelectListAsync(category => category.Id, category => category.Name, selectValue: 3);
```

For multiple selection, use `MultiSelectList` and a collection property on your model:

Para permitir várias seleções, use `MultiSelectList` e uma propriedade de coleção no model:

```csharp
ViewData["Categories"] = await _dbContext.Categories
    .ToMultiSelectListAsync(category => category.Id, category => category.Name);
```

```cshtml
@model ProductCreateViewModel
@using System.Collections.Generic
@using Microsoft.AspNetCore.Mvc.Rendering

@{
    var categories = (IEnumerable<SelectListItem>)ViewData["Categories"]!;
}

<select asp-for="CategoryIds" asp-items="categories" multiple></select>
```

`CategoryIds` must be a collection compatible with the identifier type, for example `List<int>`.

`CategoryIds` deve ser uma coleção compatível com o tipo do identificador, por exemplo `List<int>`.

## Available methods / Métodos disponíveis

- `IEnumerable<T>.ToSelectList(...)` and `IEnumerable<T>.ToMultiSelectList(...)` create lists from already materialized items.
- `IQueryable<T>.ToSelectList(...)` and `IQueryable<T>.ToMultiSelectList(...)` keep the projection in the provider and execute the query when the items are enumerated.
- `IQueryable<T>.ToSelectListAsync(...)` and `IQueryable<T>.ToMultiSelectListAsync(...)` asynchronously enumerate the projection and return `Task<SelectList>` or `Task<MultiSelectList>`.

- `IEnumerable<T>.ToSelectList(...)` e `IEnumerable<T>.ToMultiSelectList(...)` criam listas a partir de itens já materializados.
- `IQueryable<T>.ToSelectList(...)` e `IQueryable<T>.ToMultiSelectList(...)` mantêm a projeção no provider e executam a consulta quando os itens são enumerados.
- `IQueryable<T>.ToSelectListAsync(...)` e `IQueryable<T>.ToMultiSelectListAsync(...)` enumeram a projeção de forma assíncrona e retornam `Task<SelectList>` ou `Task<MultiSelectList>`.

Async methods require a provider that implements `IAsyncEnumerable<T>`, such as the async providers in Entity Framework Core. An `InvalidOperationException` is thrown if the provider does not support async enumeration.

Os métodos assíncronos exigem um provider que implemente `IAsyncEnumerable<T>`, como os providers assíncronos do Entity Framework Core. Será lançada uma `InvalidOperationException` se o provider não oferecer suporte à enumeração assíncrona.