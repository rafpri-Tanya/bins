using Microsoft.AspNetCore.Mvc;

namespace BinStoreScanner.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req) => Ok(new { message = "For MVP use ASP.NET Identity cookie auth in Web app; API JWT/cookie can be added", req.Email });
    public record LoginRequest(string Email, string Password);
}
