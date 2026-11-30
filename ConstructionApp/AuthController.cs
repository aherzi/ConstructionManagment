using ConstructionApp.Shared;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConstructionAppServer;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly DatabaseManager database;
    public AuthController(DatabaseManager database) => this.database = database;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] User credentials)
    {
        if (string.IsNullOrWhiteSpace(credentials.username) || string.IsNullOrEmpty(credentials.password))
            return BadRequest("Enter your username and password.");

        User? account = database.GetAuthenticatedUser(credentials);
        if (account == null) return Unauthorized("Incorrect username or password.");

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, account.userid.ToString()),
            new Claim(ClaimTypes.Name, account.username),
            new Claim(ClaimTypes.Role, account.role.ToString())
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
        return Ok(new { account.userid, account.username, account.role });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }
}
