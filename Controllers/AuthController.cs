using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using web_api_license.Services;

namespace web_api_license.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly ILdapService _ldapService;
        private readonly IConfiguration _configuration;

        public AuthController(ILdapService ldapService, IConfiguration configuration)
        {
            _ldapService = ldapService;
            _configuration = configuration;
        }
        
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                return BadRequest(new { message = "Username and password are required" });
            }

            // Аутентификация через LDAP
            if (_ldapService.Authenticate(model.Username, model.Password))
            {
                var userInfo = _ldapService.GetUserInfo(model.Username);
                var token = GenerateJwtToken(userInfo);
                
                return Ok(new
                {
                    Token = token,
                    User = new
                    {
                        userInfo.Username,
                        userInfo.DisplayName,
                        userInfo.Email,
                        userInfo.Groups
                    }
                });
            }

            return Unauthorized(new { message = "Invalid credentials" });
        }

        [HttpGet("userinfo")]
        [Authorize] // Добавляем атрибут авторизации
        public IActionResult GetUserInfo()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized();
            }

            // Извлекаем домен из имени пользователя
            var simpleUsername = username.Contains('\\') 
                ? username.Split('\\')[1] 
                : username;

            var userInfo = _ldapService.GetUserInfo(simpleUsername);
            return Ok(userInfo);
        }

        [HttpGet("test")]
        [Authorize]
        public IActionResult TestAuth()
        {
            var claims = User.Claims.Select(c => new { c.Type, c.Value });
            return Ok(new { 
                Message = "Authentication works!", 
                User = User.Identity?.Name,
                Claims = claims 
            });
        }

        private string GenerateJwtToken(UserInfo userInfo)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userInfo.Username),
                new Claim(ClaimTypes.NameIdentifier, userInfo.Username),
                new Claim("displayName", userInfo.DisplayName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Добавляем группы как роли
            foreach (var group in userInfo.Groups)
            {
                claims.Add(new Claim(ClaimTypes.Role, group));
            }

            // Если группы пустые, добавляем стандартную роль
            if (!userInfo.Groups.Any())
            {
                claims.Add(new Claim(ClaimTypes.Role, "Users"));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}