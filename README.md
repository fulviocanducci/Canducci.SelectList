# Canducci.SelectList

[![NuGet version](https://img.shields.io/nuget/v/Canducci.SelectList)](https://www.nuget.org/packages/Canducci.SelectList)
[![NuGet downloads](https://img.shields.io/nuget/dt/Canducci.SelectList)](https://www.nuget.org/packages/Canducci.SelectList)

A biblioteca fornece extensões para criar `SelectList` e `MultiSelectList` do ASP.NET Core a partir de `IEnumerable<T>` e `IQueryable<T>`.

## Instalação e namespace

Instale o pacote:

```powershell
dotnet add package Canducci.SelectList
```

Importe as extensões no controller:

```csharp
using Canducci.SelectList.Extensions;
```

## Consultas IQueryable e projeção

Nas extensões de `IQueryable<T>`, informe expressões para o campo de valor e o campo de texto. A projeção é adicionada à consulta antes de sua execução, para que o provider configurado (por exemplo, Entity Framework Core) traduza somente os campos necessários para SQL. Por exemplo, `category => category.Id` e `category => category.Name` resultam numa projeção equivalente a `SELECT Id, Name` (a SQL e os aliases exatos dependem do provider).

```csharp
var selectList = dbContext.Categories
    .ToSelectList(category => category.Id, category => category.Name);

var multiSelectList = dbContext.Categories
    .ToMultiSelectList(category => category.Id, category => category.Name);
```

O campo de agrupamento é opcional. Quando informado, também será incluído na projeção:

```csharp
var categories = dbContext.Categories.ToSelectList(
    category => category.Id,
    category => category.Name,
    selectValue: 3,
    dataGroudField: nameof(Category.Department));
```

## Uso em um controller MVC e na View

Exemplo assíncrono carregando as categorias, atribuindo a lista ao `ViewData` e exibindo-a num `<select>` Razor. Substitua `AppDbContext`, `Category` e `ProductCreateViewModel` pelos tipos da sua aplicação.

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

Na View `Create.cshtml`, `asp-for` conecta o campo ao model e `asp-items` usa os itens guardados no `ViewData`. Garanta também que `_ViewImports.cshtml` habilite os Tag Helpers do MVC:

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
        <option value="">-- Selecione uma categoria --</option>
    </select>
    <span asp-validation-for="CategoryId"></span>

    <button type="submit">Salvar</button>
</form>
```

Para selecionar um valor inicialmente, passe-o como `selectValue`:

```csharp
ViewData["Categories"] = await _dbContext.Categories
    .ToSelectListAsync(category => category.Id, category => category.Name, selectValue: 3);
```

Para seleção múltipla, use `MultiSelectList` e uma propriedade de coleção no model:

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

Nesse caso, `CategoryIds` deve ser uma coleção compatível com o tipo do identificador, por exemplo `List<int>`.

## Métodos disponíveis

- `IEnumerable<T>.ToSelectList(...)` e `IEnumerable<T>.ToMultiSelectList(...)`: criam as listas a partir de itens já materializados.
- `IQueryable<T>.ToSelectList(...)` e `IQueryable<T>.ToMultiSelectList(...)`: mantêm a projeção no provider e executam a consulta quando os itens forem enumerados.
- `IQueryable<T>.ToSelectListAsync(...)` e `IQueryable<T>.ToMultiSelectListAsync(...)`: materializam a projeção com enumeração assíncrona e retornam `Task<SelectList>` ou `Task<MultiSelectList>`.

Os métodos assíncronos exigem um provider que implemente `IAsyncEnumerable<T>`, como os providers assíncronos do Entity Framework Core. Se o provider não oferecer esse suporte, será lançada uma `InvalidOperationException`.