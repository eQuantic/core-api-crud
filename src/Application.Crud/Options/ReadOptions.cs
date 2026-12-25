using eQuantic.Linq.Web;

namespace eQuantic.Core.Application.Crud.Options;

public class ReadOptions
{
    public bool OnlyOwner { get; set; }
    public string[] Roles { get; set; } = [];

    /// <summary>
    ///     What the <c>filterBy</c> and the <c>orderBy</c> of a listing may reach. By default, public members and the
    ///     methods that only compute; <see cref="QueryStringOptions.AllowMethods" /> adds others.
    /// </summary>
    public QueryStringOptions? QueryString { get; set; }
}