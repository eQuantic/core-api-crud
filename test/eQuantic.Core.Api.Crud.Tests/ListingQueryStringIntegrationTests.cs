using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace eQuantic.Core.Api.Crud.Tests;

/// <summary>
/// The query string of a listing, over every way an endpoint is exposed: an auto-registered controller, a
/// hand-written one, one under a parent route, and a Minimal API endpoint. One that cannot be read is a 400,
/// and never a listing with no filter.
/// </summary>
public sealed class ListingQueryStringIntegrationTests : IDisposable
{
    private const string AutoRegisteredController = "/mvc/examples";
    private const string HandWrittenController = "/manual/examples";
    private const string ReferencedController = "/mvc/examples/5/childExamples";
    private const string MinimalApi = "/exampleWithComplexKeys";

    private readonly ControllerApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Theory]
    [InlineData(AutoRegisteredController, "name")]
    [InlineData(HandWrittenController, "name")]
    [InlineData(ReferencedController, "name")]
    [InlineData(MinimalApi, "code")]
    public async Task A_filter_and_a_sort_reach_the_service(string path, string member)
    {
        var response = await GetAsync($"{path}?filterBy={member}:eq(Foo)&orderBy={member}:desc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((1, 1), ReceivedByTheService());
    }

    [Theory]
    [InlineData(AutoRegisteredController, "filterBy=name:nope(Foo)")]
    [InlineData(AutoRegisteredController, "orderBy=name:sideways")]
    [InlineData(HandWrittenController, "filterBy=name:nope(Foo)")]
    [InlineData(HandWrittenController, "orderBy=name:sideways")]
    [InlineData(ReferencedController, "filterBy=name:nope(Foo)")]
    [InlineData(ReferencedController, "orderBy=name:sideways")]
    [InlineData(MinimalApi, "filterBy=code:nope(Foo)")]
    [InlineData(MinimalApi, "orderBy=code:sideways")]
    public async Task A_filter_or_a_sort_that_cannot_be_read_is_a_bad_request(string path, string query)
    {
        var response = await GetAsync($"{path}?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(ReceivedByTheService());
    }

    private Task<HttpResponseMessage> GetAsync(string url)
        => _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false }).GetAsync(url);

    /// <summary>How many filters and sorts the service was asked for, or null when no listing reached one.</summary>
    private (int Filters, int Sorts)? ReceivedByTheService()
    {
        if (_factory.Examples.LastPagedRequest is { } examples)
            return (examples.FilterBy?.Count ?? 0, examples.OrderBy?.Count ?? 0);

        if (_factory.Children.LastPagedRequest is { } children)
            return (children.FilterBy?.Count ?? 0, children.OrderBy?.Count ?? 0);

        if (_factory.Complex.LastPagedRequest is { } complex)
            return (complex.FilterBy?.Count ?? 0, complex.OrderBy?.Count ?? 0);

        return null;
    }
}
