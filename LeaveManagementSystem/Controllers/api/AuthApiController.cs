using BCrypt.Net;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.DTOs;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;

namespace LeaveManagementSystem.Controllers.Api
{
    //[Route("api/[controller]")]
    [Route("api/auth")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;


        public AuthApiController(ApplicationDbContext context, IEmailService emailService, IConfiguration configuration)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                // 1. Check karo email already exist karta hai ya nahi
                if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                {
                    return BadRequest(new { message = "Email already registered" });
                }

                // 2. Naya User object banao (Plain Text Password ke sath)
                var user = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,

                    // ✅ SEEDHA PLAIN TEXT PASSWORD SAVE KARO (Bina Hash ke)
                    // Note: Agar tumhare model mein property ka naam 'PasswordHash' hai, toh usko 'Password' ya apne actual column name se change kar lena
                    PasswordHash = request.Password,

                    RoleId = 3, // Employee Role
                    ManagerId = 2,                // Default Manager
                    TotalLeavesAllowed = 6,       // Default Allowed Leaves
                    CurrentSalary = 60000,        // Default Starting Salary
                    CreatedAt = DateTime.UtcNow
                };

                // 3. Database mein save karo
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Account created successfully! You can now login."
                });
            }
            catch (Exception ex)
            {
                // ✅ Asli error (Inner Exception) ko capture karo
                string detailedError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                // Visual Studio ke Output window mein bhi print kar do taaki tum dekh sako
                System.Diagnostics.Debug.WriteLine($"REGISTRATION ERROR: {detailedError}");

                return StatusCode(500, new
                {
                    message = "Registration failed",
                    error = detailedError // ✅ Ab ye asli SQL error dikhayega
                });
            }
        }


        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user != null)
            {
                // Random secure token
                var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

                // DB mein sirf hash save karo, asal token nahi
                user.ResetTokenHash = HashToken(token);
                user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);
                await _context.SaveChangesAsync();

                var baseUrl = _configuration["AppSettings:AppUrl"]!.TrimEnd('/');
                var link = $"{baseUrl}/Account/ResetPassword?email={Uri.EscapeDataString(user.Email)}&token={token}";


                var body = $@"
            <h3>Password Reset</h3>
            <p>Apna password reset karne ke liye neeche click karein:</p>
            <p><a href='{link}'>Reset Password</a></p>
            <p>Ye link 30 minute mein expire ho jayega.</p>";

                await _emailService.SendEmailAsync(user.Email, "Reset your password", body);
            }

            // Email exist kare ya na kare, response same rakho (security)
            return Ok(new { message = "Agar ye email registered hai to reset link bhej diya gaya hai." });
        }


        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null ||
                user.ResetTokenHash == null ||
                user.ResetTokenExpiry < DateTime.UtcNow ||
                user.ResetTokenHash != HashToken(dto.Token))
            {
                return BadRequest(new { message = "Link invalid hai ya expire ho chuka hai." });
            }


            user.PasswordHash = dto.NewPassword;

            // Token ek dafa use ho sakta hai
            user.ResetTokenHash = null;
            user.ResetTokenExpiry = null;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password reset ho gaya. Ab login karein." });
        }

        private static string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        // DTOs
        public class RegisterRequest { public string FullName { get; set; } public string Email { get; set; } public string Password { get; set; } }
        public class ForgotPasswordRequest { public string Email { get; set; } }
        public class ResetPasswordRequest { public string Email { get; set; } public string Token { get; set; } public string NewPassword { get; set; } }


        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            // 1. User ko database mein dhundo
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            // 2. Check karo ke user exist karta hai aur password sahi hai
            if (user == null || user.PasswordHash != loginDto.Password)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            // 3. JWT Token generate karo
            var token = GenerateJwtToken(user);

            // 4. Response bhejo
            return Ok(new
            {
                token = token,
                userId = user.Id,
                fullName = user.FullName,
                email = user.Email,
                role = user.Role.Name
            });
        }

        // JWT Token Generate karne ka helper method
        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["JwtSettings:ExpirationInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

