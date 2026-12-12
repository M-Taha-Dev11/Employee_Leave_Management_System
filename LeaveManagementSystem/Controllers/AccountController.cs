using BCrypt.Net;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LeaveManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AccountController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // ✅ 1. GET ACTION: Login Page dikhane ke liye
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

   
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ValidateToken()
        {
            var authHeader = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Json(new { valid = false, message = "No token provided" });
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            try
            {
                var secretKey = _configuration["JwtSettings:SecretKey"];
                var issuer = _configuration["JwtSettings:Issuer"];
                var audience = _configuration["JwtSettings:Audience"];

                if (string.IsNullOrEmpty(secretKey))
                {
                    return Json(new { valid = false, message = "JWT configuration missing" });
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = key,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var role = principal.FindFirst(ClaimTypes.Role)?.Value;
                var fullName = principal.FindFirst("FullName")?.Value;

                return Json(new
                {
                    valid = true,
                    userId = userId,
                    role = role,
                    fullName = fullName,
                    message = "Token is valid"
                });
            }
            catch
            {
                return Json(new { valid = false, message = "Token is invalid or expired" });
            }
        }

        // ✅ 4. REGISTER PAGE (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult ForgotPassword() => View();
        public IActionResult ResetPassword() => View(); // token JS URL se khud parh legi

        // ✅ 7. LOGOUT (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Logout()
        {
            return RedirectToAction("Login");
        }

        
        
    }
}