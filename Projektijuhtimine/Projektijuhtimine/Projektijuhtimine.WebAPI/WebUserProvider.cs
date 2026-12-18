using System.Security.Claims;
using Projektijuhtimine.Application.Authentication;
namespace Projektijuhtimine.WebAPI;
public class WebUserProvider : IUserProvider
{
    private readonly IHttpContextAccessor _accessor;
    public WebUserProvider(IHttpContextAccessor accessor) => _accessor=accessor;
    public int? GetUserId()
    {
        var value = _accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
