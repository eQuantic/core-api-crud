# eQuantic.Core.Api.Crud Library

The **eQuantic Core API CRUD** provides all the implementation needed to publish CRUD APIs.

To install **eQuantic.Core.Api.Crud**, run the following command in the [Package Manager Console](https://docs.nuget.org/docs/start-here/using-the-package-manager-console)
```dos
Install-Package eQuantic.Core.Api.Crud
```

## Example of implementation

### The data entities
```csharp
[Table("orders")]
public class OrderData : EntityDataBase
{
    [Key]
    public string Id { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    
    public virtual ICollection<OrderItemData> Items { get; set; } = new HashSet<OrderItemData>();
}

[Table("orderItems")]
public class OrderItemData : EntityDataBase, IWithReferenceId<OrderItemData, int>
{
    [Key]
    public int Id { get; set; }
    public int OrderId { get; set; }
    
    [ForeignKey(nameof(OrderId))]
    public virtual OrderData? Order { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
}
```

### The models
```csharp
public class Order
{
    public string Id { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

### The request models
```csharp
public class OrderRequest
{
    public DateTime? Date { get; set; }
}

public class OrderItemRequest
{
    public string? Name { get; set; }
}
```
### The mappers

```csharp
public class OrderMapper : IMapper<OrderData, Order>, IMapper<OrderRequest, OrderData>
{
    public Order? Map(OrderData? source)
    {
        return Map(source, new Order());
    }

    public Order? Map(OrderData? source, Order? destination)
    {
        if (source == null)
        {
            return null;
        }

        if (destination == null)
        {
            return Map(source);
        }

        destination.Id = source.Id;
        destination.Date = source.Date;

        return destination;
    }

    public OrderData? Map(OrderRequest? source)
    {
        return Map(source, new OrderData());
    }

    public OrderData? Map(OrderRequest? source, OrderData? destination)
    {
        if (source == null)
        {
            return null;
        }

        if (destination == null)
        {
            return Map(source);
        }
        
        destination.Date = source.Date ?? DateTime.UtcNow;

        return destination;
    }
}
```
### The services
```csharp
public interface IOrderService : ICrudService<Order, OrderRequest>
{
    
}

[MapCrudEndpoints]
public class OrderService : CrudServiceBase<Order, OrderRequest, OrderData, UserData>, IOrderService
{
    public OrderService(IQueryableUnitOfWork unitOfWork, IMapperFactory mapperFactory) : base(unitOfWork, mapperFactory)
    {
    }
}
```

#### What a query string may reach

The `filterBy` of a listing names public members and calls methods that only compute, such as `name.toLower()`. Its
`orderBy` names members. Anything else throws `ExpressionSerializationException`, which the exception filter of
`eQuantic.Core.Api` answers with **400**. A service allows a method of its own in its options:

```csharp
public OrderService(/* ... */) : base(/* ... */, options =>
    options.QueryString = new QueryStringOptions().AllowMethods(typeof(string), nameof(string.Replace)))
```

A `filterBy` or an `orderBy` that cannot be read, such as `filterBy=name:nope(Foo)`, is a **400** too, on a controller
and on a Minimal API endpoint alike. It never reaches the service as a listing with no filter.

### The `Program.cs`

```csharp
var builder = WebApplication.CreateBuilder(args);
var assembly = typeof(Program).Assembly;

builder.Services.AddDbContext<ExampleDbContext>(opt =>
    opt.UseInMemoryDatabase("ExampleDb"));
        
builder.Services.AddQueryableRepositories<ExampleUnitOfWork>(opt =>
{
    opt.FromAssembly(assembly)
        .AddLifetime(ServiceLifetime.Scoped);
});

builder.Services
    .AddMappers(opt => opt.FromAssembly(assembly))
    .AddTransient<IExampleService, ExampleService>()
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services
    .AddEndpointsApiExplorer()
    .AddApiDocumentation(opt => opt.WithTitle("Example API"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseApiDocumentation();
}

app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();
app.MapCrud<Order, OrderRequest, IOrderService>();

app.Run();
```

or

```csharp
...
app.MapAllCrud(opt => opt.FromAssembly(assembly));
app.Run();
```

## Using MVC Controllers (traditional style)

Besides the Minimal API endpoints, the same services can be exposed through MVC controllers, with the
same routes, references, complex keys, verbs and authorization. There are two ways to use it.

### Auto-registered controllers

Mirrors `MapAllCrud`: every service annotated with `[MapCrudEndpoints]` gets a generated controller.

```csharp
builder.Services
    .AddControllers()
    .AddCrudControllers(opt => opt.FromAssembly(assembly));

// ...
app.MapControllers();
```

`AddCrudControllers` reuses the same option model as `MapAllCrud` (route format, validation,
authorization, references). Use `WithGroup("...")` to mount every generated controller under a shared
prefix (useful, for example, to expose them side by side with the Minimal API endpoints):

```csharp
builder.Services
    .AddControllers()
    .AddCrudControllers(opt => opt.FromAssembly(assembly).WithGroup("mvc"));
```

### Explicit controllers

Derive from `CrudControllerBase<TEntity, TRequest, TKey>` (or `ReaderControllerBase<TEntity, TKey>`
for read-only) and declare a route:

```csharp
[Route("v1/orders")]
public class OrdersController : CrudControllerBase<Order, OrderRequest, string>
{
    public OrdersController(IOrderService service) : base(service)
    {
    }
}
```

Referenced and complex-key variants are also available
(`ReferencedCrudControllerBase<...>`, `ReferencedReaderControllerBase<...>`).