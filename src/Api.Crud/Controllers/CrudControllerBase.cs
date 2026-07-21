using eQuantic.Core.Api.Crud.Binders;
using eQuantic.Core.Api.Crud.Extensions;
using eQuantic.Core.Application.Crud.Services;
using eQuantic.Core.Domain.Entities;
using eQuantic.Core.Domain.Entities.Requests;
using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace eQuantic.Core.Api.Crud.Controllers;

/// <summary>
/// CRUD controller base. Adds <c>Create</c>, <c>Update</c> and <c>Delete</c> on top of
/// <see cref="ReaderControllerBase{TEntity, TKey}"/>, mirroring
/// <see cref="Handlers.CrudEndpointHandlers{TEntity,TRequest,TService,TKey}"/>.
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TKey"></typeparam>
[ApiController]
public abstract class CrudControllerBase<TEntity, TRequest, TKey>
    : ReaderControllerBase<TEntity, TKey>, ICrudController<TEntity, TRequest, TKey>
    where TEntity : class, IDomainEntity, new()
    where TKey : notnull
{
    private readonly ICrudService<TEntity, TRequest, TKey> _service;

    /// <summary>
    /// Initializes a new instance of the <see cref="CrudControllerBase{TEntity, TRequest, TKey}"/> class
    /// </summary>
    /// <param name="service"></param>
    protected CrudControllerBase(ICrudService<TEntity, TRequest, TKey> service) : base(service)
    {
        _service = service;
    }

    /// <summary>
    /// Create an entity
    /// </summary>
    [HttpPost("")]
    public virtual async Task<ActionResult<TKey>> Create(
        [FromBody] TRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(new CreateRequest<TRequest>(request), cancellationToken);
        return CreatedResult(result);
    }

    /// <summary>
    /// Update an entity by identifier
    /// </summary>
    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Update(
        [ModelBinder(typeof(KeyModelBinder))] TKey id,
        [FromBody] TRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(new UpdateRequest<TRequest, TKey>(id, request), cancellationToken);
        return result ? Ok() : BadRequest();
    }

    /// <summary>
    /// Delete an entity by identifier
    /// </summary>
    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(
        [ModelBinder(typeof(KeyModelBinder))] TKey id,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteAsync(new ItemRequest<TKey>(id), cancellationToken);
        return result ? Ok() : BadRequest();
    }

    /// <summary>
    /// Builds the 201 Created result, resolving the <c>GetById</c> location when possible.
    /// </summary>
    protected ActionResult<TKey> CreatedResult(TKey key)
    {
        var url = Url.Action(nameof(GetById), GetCreatedRouteValues(key));
        return url != null
            ? Created(url, key)
            : StatusCode(StatusCodes.Status201Created, key);
    }

    /// <summary>
    /// Builds the route values used to resolve the created entity location.
    /// Override to inject additional values (e.g. a referenced parent identifier).
    /// </summary>
    protected virtual RouteValueDictionary GetCreatedRouteValues(TKey key)
    {
        var values = new RouteValueDictionary();
        if (RoutePatternBuilder.IsPrimitiveKey(typeof(TKey)))
        {
            values["id"] = key;
        }
        else
        {
            foreach (var property in typeof(TKey).GetProperties())
            {
                values[property.Name.Camelize()!] = property.GetValue(key);
            }
        }

        return values;
    }
}
