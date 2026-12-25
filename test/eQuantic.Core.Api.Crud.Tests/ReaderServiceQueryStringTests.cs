using System.Reflection;
using eQuantic.Core.Api.Sample.Entities;
using eQuantic.Core.Api.Sample.Entities.Data;
using eQuantic.Core.Application;
using eQuantic.Core.Application.Crud.Options;
using eQuantic.Core.Application.Crud.Services;
using eQuantic.Core.Data.Repository;
using eQuantic.Core.Data.Repository.Options;
using eQuantic.Core.DataModel;
using eQuantic.Core.Domain.Entities;
using eQuantic.Core.Domain.Entities.Requests;
using eQuantic.Linq.Expressions;
using eQuantic.Linq.Web;
using eQuantic.Mapper;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace eQuantic.Core.Api.Crud.Tests;

/// <summary>What the <c>filterBy</c> and the <c>orderBy</c> of a request become in the query the repository receives.</summary>
public sealed class ReaderServiceQueryStringTests
{
    /// <summary>No store behind the service: the query is taken on its way there.</summary>
    private sealed class NoStore : IQueryableUnitOfWork
    {
        public IAsyncQueryableRepository<TEntity, TKey> GetAsyncQueryableRepository<TEntity, TKey>()
            where TEntity : class, IEntity<TKey> => null!;

        public IQueryableRepository<TEntity, TKey> GetQueryableRepository<TEntity, TKey>()
            where TEntity : class, IEntity<TKey> => throw new NotSupportedException();

        public IRepository<TEntity, TKey> GetRepository<TEntity, TKey>()
            where TEntity : class, IEntity<TKey> => throw new NotSupportedException();

        public IAsyncRepository<TEntity, TKey> GetAsyncRepository<TEntity, TKey>()
            where TEntity : class, IEntity<TKey> => throw new NotSupportedException();

        public Data.Repository.ISet<TEntity> CreateSet<TEntity>() where TEntity : class, IEntity => throw new NotSupportedException();

        public int Commit() => throw new NotSupportedException();

        public int Commit(Action<SaveOptions> options) => throw new NotSupportedException();

        public int CommitAndRefreshChanges() => throw new NotSupportedException();

        public int CommitAndRefreshChanges(Action<SaveOptions> options) => throw new NotSupportedException();

        public Task<int> CommitAndRefreshChangesAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task<int> CommitAndRefreshChangesAsync(Action<SaveOptions> options, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<int> CommitAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task<int> CommitAsync(Action<SaveOptions> options, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public void RollbackChanges() => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }

    public class Unused : DispatchProxy
    {
        protected override object? Invoke(MethodInfo? method, object?[]? args) => null;
    }

    private sealed class Reached : Exception;

    private sealed class Reader(Action<ReadOptions>? options) :
        ReaderServiceBase<Example, ExampleData>(DispatchProxy.Create<IApplicationContext<int>, Unused>(),
            new NoStore(), DispatchProxy.Create<IMapperFactory, Unused>(),
            NullLogger.Instance, options)
    {
        public QueryOptions<ExampleData>? Asked { get; private set; }

        protected override Task OnBeforeGetPagedListAsync(PagedListRequest<Example> request,
            QueryOptions<ExampleData> options, CancellationToken cancellationToken = default)
        {
            Asked = options;
            throw new Reached();
        }
    }

    private static async Task<QueryOptions<ExampleData>> AskAsync(string? filterBy, string? orderBy, Action<ReadOptions>? options = null)
    {
        FilteringCollection<Example>? filter = null;
        SortingCollection<Example>? sort = null;
        Assert.True(filterBy is null || FilteringCollection<Example>.TryParse(filterBy, null, out filter));
        Assert.True(orderBy is null || SortingCollection<Example>.TryParse(orderBy, null, out sort));

        var reader = new Reader(options);
        try
        {
            await reader.GetPagedListAsync(new PagedListRequest<Example>(1, 10, filter, sort));
        }
        catch (Reached)
        {
            // It got as far as the store.
        }

        return reader.Asked!;
    }

    [Fact]
    public async Task A_filter_and_a_sort_over_members_reach_the_repository()
    {
        var asked = await AskAsync("name.toLower():eq(foo)", "name:desc,id");

        Assert.True(asked.Filter!.Compile()(new ExampleData { Name = "FOO" }));
        Assert.False(asked.Filter.Compile()(new ExampleData { Name = "BAR" }));
        Assert.Equal(["Name", "Id"], asked.Sortings.Select(sort => sort.Path));
    }

    // GHSA-f532-7cqm-9v5v. Never a listing with no filter, and never an error of another kind: the API answers 400 to this one.
    [Theory]
    [InlineData("getType():neq(null)", null)]
    [InlineData("name.replace(-,x):eq(axb)", null)]
    [InlineData("nothing:eq(1)", null)]
    [InlineData(null, "nothing:desc")]
    [InlineData(null, "name.replace(-,x)")]
    [InlineData(null, "name.toLower()")]
    [InlineData(null, "name.toLower():desc")]
    public async Task What_a_query_string_may_not_reach_is_refused(string? filterBy, string? orderBy)
    {
        await Assert.ThrowsAnyAsync<ExpressionSerializationException>(() => AskAsync(filterBy, orderBy));
    }

    [Fact]
    public async Task A_method_the_service_allows_is_reached()
    {
        var asked = await AskAsync("name.replace(-,x):eq(axb)", null, read =>
            read.QueryString = new QueryStringOptions().AllowMethods(typeof(string), nameof(string.Replace)));

        Assert.True(asked.Filter!.Compile()(new ExampleData { Name = "a-b" }));
        Assert.False(asked.Filter.Compile()(new ExampleData { Name = "ab" }));
    }
}
