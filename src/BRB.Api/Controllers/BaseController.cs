using System.Security.Claims;
using BRB.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BRB.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(claim, out var id) ? id : Guid.Empty;
    }

    protected IActionResult Ok<T>(T data) =>
        base.Ok(ApiResponse<T>.Ok(data));

    protected IActionResult Fail(string error, string? code = null, int statusCode = 400) =>
        statusCode switch
        {
            401 => Unauthorized(ApiResponse<object?>.Fail(error, code)),
            403 => StatusCode(403, ApiResponse<object?>.Fail(error, code)),
            404 => NotFound(ApiResponse<object?>.Fail(error, code)),
            409 => Conflict(ApiResponse<object?>.Fail(error, code)),
            _ => BadRequest(ApiResponse<object?>.Fail(error, code)),
        };

    protected IActionResult Created<T>(T data) =>
        StatusCode(201, ApiResponse<T>.Ok(data));
}
