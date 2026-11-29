using Canducci.SelectList.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Canducci.SelectList.Tests
{
    public class SelectListTest
    {
        [Fact]
        public void ToSelectList_from_ienumerable_projects_value_and_text_fields()
        {
            var list = Categories().ToSelectList(nameof(Category.Id), nameof(Category.Name));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item =>
                {
                    Assert.Equal("1", item.Value);
                    Assert.Equal("Hardware", item.Text);
                    Assert.False(item.Selected);
                },
                item =>
                {
                    Assert.Equal("2", item.Value);
                    Assert.Equal("Books", item.Text);
                    Assert.False(item.Selected);
                },
                item =>
                {
                    Assert.Equal("3", item.Value);
                    Assert.Equal("Music", item.Text);
                    Assert.False(item.Selected);
                });
        }

        [Fact]
        public void ToSelectList_from_ienumerable_marks_the_requested_value_selected()
        {
            var list = Categories().ToSelectList(
                nameof(Category.Id),
                nameof(Category.Name),
                selectValue: 2);

            Assert.Collection(list.Cast<SelectListItem>(),
                item => Assert.False(item.Selected),
                item => Assert.True(item.Selected),
                item => Assert.False(item.Selected));
        }

        [Fact]
        public void ToSelectList_from_ienumerable_uses_the_group_field()
        {
            var list = Categories().ToSelectList(
                nameof(Category.Id),
                nameof(Category.Name),
                dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal("Technology", items[0].Group.Name);
            Assert.Equal("Literature", items[1].Group.Name);
            Assert.Equal("Entertainment", items[2].Group.Name);
        }

        [Fact]
        public void ToSelectList_from_empty_ienumerable_returns_no_items()
        {
            var list = Array.Empty<Category>().ToSelectList(nameof(Category.Id), nameof(Category.Name));

            Assert.Empty(list.Items);
        }

        [Fact]
        public void ToMultiSelectList_from_ienumerable_projects_value_and_text_fields()
        {
            var list = Categories().ToMultiSelectList(nameof(Category.Id), nameof(Category.Name));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item =>
                {
                    Assert.Equal("1", item.Value);
                    Assert.Equal("Hardware", item.Text);
                    Assert.False(item.Selected);
                },
                item =>
                {
                    Assert.Equal("2", item.Value);
                    Assert.Equal("Books", item.Text);
                    Assert.False(item.Selected);
                },
                item =>
                {
                    Assert.Equal("3", item.Value);
                    Assert.Equal("Music", item.Text);
                    Assert.False(item.Selected);
                });
        }

        [Fact]
        public void ToMultiSelectList_from_ienumerable_marks_all_requested_values_selected()
        {
            var list = Categories().ToMultiSelectList(
                nameof(Category.Id),
                nameof(Category.Name),
                selectValues: new[] { 1, 3 });
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item => Assert.True(item.Selected),
                item => Assert.False(item.Selected),
                item => Assert.True(item.Selected));
        }

        [Fact]
        public void ToMultiSelectList_from_ienumerable_uses_the_group_field()
        {
            var list = Categories().ToMultiSelectList(
                nameof(Category.Id),
                nameof(Category.Name),
                dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal("Technology", items[0].Group.Name);
            Assert.Equal("Literature", items[1].Group.Name);
            Assert.Equal("Entertainment", items[2].Group.Name);
        }

        [Fact]
        public void ToMultiSelectList_from_empty_ienumerable_returns_no_items()
        {
            var list = Array.Empty<Category>().ToMultiSelectList(nameof(Category.Id), nameof(Category.Name));

            Assert.Empty(list.Items);
        }

        [Fact]
        public void ToSelectList_from_iqueryable_preserves_source_filter_and_order_and_projects_selected_fields()
        {
            var list = Categories()
                .AsQueryable()
                .Where(category => category.Id != 2)
                .OrderByDescending(category => category.Id)
                .ToSelectList(category => category.Id, category => category.Name);
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item =>
                {
                    Assert.Equal("3", item.Value);
                    Assert.Equal("Music", item.Text);
                },
                item =>
                {
                    Assert.Equal("1", item.Value);
                    Assert.Equal("Hardware", item.Text);
                });
        }

        [Fact]
        public void ToSelectList_from_iqueryable_supports_computed_selectors_and_selected_value()
        {
            var list = Categories().AsQueryable().ToSelectList(
                category => category.Id.ToString(),
                category => category.Name.ToUpperInvariant(),
                selectValue: "2");
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal("HARDWARE", items[0].Text);
            Assert.Equal("BOOKS", items[1].Text);
            Assert.True(items[1].Selected);
        }

        [Fact]
        public void ToSelectList_from_iqueryable_includes_the_optional_group_field()
        {
            var list = Categories().AsQueryable().ToSelectList(
                category => category.Id,
                category => category.Name,
                dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal("Technology", items[0].Group.Name);
            Assert.Equal("Literature", items[1].Group.Name);
            Assert.Equal("Entertainment", items[2].Group.Name);
        }

        [Fact]
        public void ToSelectList_from_iqueryable_does_not_read_unselected_source_properties()
        {
            var source = new[] { new ProjectionProbe { Id = 7, Name = "Projected" } }.AsQueryable();

            var items = source.ToSelectList(probe => probe.Id, probe => probe.Name).Cast<SelectListItem>().ToList();

            var item = Assert.Single(items);
            Assert.Equal("7", item.Value);
            Assert.Equal("Projected", item.Text);
        }

        [Fact]
        public void ToSelectList_from_empty_iqueryable_returns_no_items()
        {
            var list = Array.Empty<Category>().AsQueryable()
                .ToSelectList(category => category.Id, category => category.Name);

            Assert.Empty(list.Items);
        }

        [Fact]
        public void ToMultiSelectList_from_iqueryable_projects_fields_and_marks_multiple_values_selected()
        {
            var list = Categories().AsQueryable().ToMultiSelectList(
                category => category.Id,
                category => category.Name,
                selectValues: new[] { 2, 3 });
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item => Assert.False(item.Selected),
                item => Assert.True(item.Selected),
                item => Assert.True(item.Selected));
            Assert.Equal(new[] { "1", "2", "3" }, items.Select(item => item.Value));
            Assert.Equal(new[] { "Hardware", "Books", "Music" }, items.Select(item => item.Text));
        }

        [Fact]
        public void ToMultiSelectList_from_iqueryable_includes_the_optional_group_field()
        {
            var list = Categories().AsQueryable().ToMultiSelectList(
                category => category.Id,
                category => category.Name,
                dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal("Technology", items[0].Group.Name);
            Assert.Equal("Literature", items[1].Group.Name);
            Assert.Equal("Entertainment", items[2].Group.Name);
        }

        [Fact]
        public void ToMultiSelectList_from_empty_iqueryable_returns_no_items()
        {
            var list = Array.Empty<Category>().AsQueryable()
                .ToMultiSelectList(category => category.Id, category => category.Name);

            Assert.Empty(list.Items);
        }

        [Fact]
        public async Task ToSelectListAsync_materializes_projected_items_asynchronously()
        {
            var list = await AsAsyncQueryable(Categories())
                .ToSelectListAsync(category => category.Id, category => category.Name);
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Equal(new[] { "1", "2", "3" }, items.Select(item => item.Value));
            Assert.Equal(new[] { "Hardware", "Books", "Music" }, items.Select(item => item.Text));
            Assert.All(items, item => Assert.False(item.Selected));
        }

        [Fact]
        public async Task ToSelectListAsync_preserves_selection_grouping_and_query_composition()
        {
            var list = await AsAsyncQueryable(Categories())
                .Where(category => category.Id > 1)
                .OrderBy(category => category.Id)
                .ToSelectListAsync(
                    category => category.Id,
                    category => category.Name,
                    selectValue: 3,
                    dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item =>
                {
                    Assert.Equal("2", item.Value);
                    Assert.Equal("Books", item.Text);
                    Assert.Equal("Literature", item.Group.Name);
                    Assert.False(item.Selected);
                },
                item =>
                {
                    Assert.Equal("3", item.Value);
                    Assert.Equal("Music", item.Text);
                    Assert.Equal("Entertainment", item.Group.Name);
                    Assert.True(item.Selected);
                });
        }

        [Fact]
        public async Task ToMultiSelectListAsync_materializes_items_and_selects_each_requested_value()
        {
            var list = await AsAsyncQueryable(Categories())
                .ToMultiSelectListAsync(
                    category => category.Id,
                    category => category.Name,
                    selectValues: new[] { 1, 3 });
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item => Assert.True(item.Selected),
                item => Assert.False(item.Selected),
                item => Assert.True(item.Selected));
            Assert.Equal(new[] { "1", "2", "3" }, items.Select(item => item.Value));
            Assert.Equal(new[] { "Hardware", "Books", "Music" }, items.Select(item => item.Text));
        }

        [Fact]
        public async Task ToMultiSelectListAsync_includes_grouping_and_preserves_a_composed_query()
        {
            var list = await AsAsyncQueryable(Categories())
                .Where(category => category.Id < 3)
                .OrderByDescending(category => category.Id)
                .ToMultiSelectListAsync(
                    category => category.Id,
                    category => category.Name,
                    dataGroudField: nameof(Category.Department));
            var items = list.Cast<SelectListItem>().ToList();

            Assert.Collection(items,
                item =>
                {
                    Assert.Equal("2", item.Value);
                    Assert.Equal("Books", item.Text);
                    Assert.Equal("Literature", item.Group.Name);
                },
                item =>
                {
                    Assert.Equal("1", item.Value);
                    Assert.Equal("Hardware", item.Text);
                    Assert.Equal("Technology", item.Group.Name);
                });
        }

        [Fact]
        public async Task ToSelectListAsync_returns_an_empty_list_for_an_empty_query()
        {
            var list = await AsAsyncQueryable(Array.Empty<Category>())
                .ToSelectListAsync(category => category.Id, category => category.Name);

            Assert.Empty(list.Items);
        }

        [Fact]
        public async Task ToMultiSelectListAsync_returns_an_empty_list_for_an_empty_query()
        {
            var list = await AsAsyncQueryable(Array.Empty<Category>())
                .ToMultiSelectListAsync(category => category.Id, category => category.Name);

            Assert.Empty(list.Items);
        }

        [Fact]
        public async Task ToSelectListAsync_throws_if_query_provider_does_not_support_async_enumeration()
        {
            var query = Categories().AsQueryable();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                query.ToSelectListAsync(category => category.Id, category => category.Name));
        }

        [Fact]
        public async Task ToMultiSelectListAsync_throws_if_query_provider_does_not_support_async_enumeration()
        {
            var query = Categories().AsQueryable();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                query.ToMultiSelectListAsync(category => category.Id, category => category.Name));
        }

        private static Category[] Categories()
        {
            return new[]
            {
                new Category { Id = 1, Name = "Hardware", Department = "Technology" },
                new Category { Id = 2, Name = "Books", Department = "Literature" },
                new Category { Id = 3, Name = "Music", Department = "Entertainment" }
            };
        }

        private static IQueryable<T> AsAsyncQueryable<T>(IEnumerable<T> source)
        {
            return new AsyncQuery<T>(source.AsQueryable());
        }

        private sealed class Category
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string Department { get; set; }
        }

        private sealed class ProjectionProbe
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public string Unselected => throw new InvalidOperationException("Unselected property was evaluated.");
        }

        private sealed class AsyncQuery<T> : IOrderedQueryable<T>, IAsyncEnumerable<T>
        {
            private readonly AsyncQueryProvider _provider;
            private readonly Expression _expression;

            public AsyncQuery(IQueryable<T> source)
                : this(new AsyncQueryProvider(source.Provider), source.Expression)
            {
            }

            public AsyncQuery(AsyncQueryProvider provider, Expression expression)
            {
                _provider = provider;
                _expression = expression;
            }

            public Type ElementType => typeof(T);

            public Expression Expression => _expression;

            public IQueryProvider Provider => _provider;

            public IEnumerator<T> GetEnumerator()
            {
                return _provider.Execute<IEnumerable<T>>(_expression).GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            {
                return EnumerateAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);
            }

            private async IAsyncEnumerable<T> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken)
            {
                foreach (var item in _provider.Execute<IEnumerable<T>>(_expression))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    yield return item;
                    await Task.Yield();
                }
            }
        }

        private sealed class AsyncQueryProvider : IQueryProvider
        {
            private readonly IQueryProvider _innerProvider;

            public AsyncQueryProvider(IQueryProvider innerProvider)
            {
                _innerProvider = innerProvider;
            }

            public IQueryable CreateQuery(Expression expression)
            {
                var elementType = expression.Type.GetGenericArguments().Single();
                return (IQueryable)Activator.CreateInstance(
                    typeof(AsyncQuery<>).MakeGenericType(elementType),
                    this,
                    expression);
            }

            public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
            {
                return new AsyncQuery<TElement>(this, expression);
            }

            public object Execute(Expression expression)
            {
                return _innerProvider.Execute(expression);
            }

            public TResult Execute<TResult>(Expression expression)
            {
                return _innerProvider.Execute<TResult>(expression);
            }
        }
    }
}
