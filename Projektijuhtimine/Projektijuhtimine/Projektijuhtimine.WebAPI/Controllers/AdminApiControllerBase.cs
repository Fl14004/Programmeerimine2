using Microsoft.AspNetCore.Authorization;
namespace Projektijuhtimine.WebAPI.Controllers;
[Authorize(Roles = "Admin")]
public abstract class AdminApiControllerBase : ApiControllerBase { }
