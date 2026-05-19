using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PortfolioBackend.Models;
using PortfolioBackend.Services;

namespace PortfolioBackend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly User _store;
    private readonly IConfiguration _config;

    public AuthController(User store, IConfiguration config)
    {
        _store = store;
        _config = config;
    }

    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<IActionResult> Signup(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest("Enter email");

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Enter password");

        if (string.IsNullOrWhiteSpace(request.Role))
            return BadRequest("Select role");

        var users = await _store.LoadAsync();

        var exists = users.Any(u =>
            u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));

        if (exists)
            return BadRequest("User already exists");

        var user = new UserModel
        {
            Email = request.Email,
            Password = request.Password,
            Role = request.Role,
            Name = request.Email.Split("@")[0].Trim()
        };

        users.Add(user);
        await _store.SaveAsync(users);

        return Ok(new
        {
            message = "Signup successful"
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return BadRequest("Enter email");

        if (string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Enter password");

        if (string.IsNullOrWhiteSpace(request.Role))
            return BadRequest("Select role");

        var users = await _store.LoadAsync();

        var user = users.FirstOrDefault(u =>
            u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)
            && u.Password == request.Password
            && u.Role == request.Role);

        if (user == null)
            return BadRequest("Invalid credentials");

        var token = CreateJwtToken(user);

        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(2),
            Path = "/"
        });

        return Ok(new
        {
            message = "Login successful",
            user = new
            {
                email = user.Email,
                role = user.Role,
                name = user.Name
            }
        });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var role = User.FindFirstValue(ClaimTypes.Role);
        var name = User.FindFirstValue(ClaimTypes.Name);

        return Ok(new
        {
            email,
            role,
            name
        });
    }
    [HttpPost("logout")]
public IActionResult Logout()
{
    Response.Cookies.Delete("jwt", new CookieOptions
    {
        HttpOnly = true,
        Secure = false,
        SameSite = SameSiteMode.Lax,
        Path = "/"
    });

    return Ok(new
    {
        message = "Logout successful"
    });
}

    private string CreateJwtToken(UserModel user)
    {
        var jwtKey = _config["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new Exception("JWT Key missing in appsettings.json");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}