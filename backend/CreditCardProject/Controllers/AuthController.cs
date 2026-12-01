using Microsoft.AspNetCore.Mvc;
using Service.Interface;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ILogin _loginService;

    // כאן אנחנו מגדירים DTO מקומי וספציפי רק למה שאנחנו צריכים
    
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public AuthController(IConfiguration config, ILogin loginService)
    {
        _config = config;
        _loginService = loginService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request) // שימוש ב-LoginDto שלנו
    {
        var user = await _loginService.AuthenticateAsync(request.Email, request.Password);

        if (user == null)
        {
            return Unauthorized("אימייל או סיסמה שגויים");
        }

        var jwtSettings = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("UserName", user.Name),
            new Claim("IsAdmin", user.IsAdmin.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["DurationInMinutes"])),
            signingCredentials: creds
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            // אנחנו מחזירים אובייקט משתמש מסודר שה-Frontend מצפה לו
            user = new
            {
                id = user.Id,
                name = user.Name,
                email = user.Email,
                isAdmin = user.IsAdmin // חשוב להוסיף את זה כאן!
            }
        });
    }

}