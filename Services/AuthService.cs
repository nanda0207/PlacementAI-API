using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PlacementAI.API.Data;
using PlacementAI.API.DTOs;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(bool Success, string Message, AuthResponseDto? Data)> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
            {
                return (false, "Email is already registered.", null);
            }

            var user = new User
            {
                Email = dto.Email,
                FullName = dto.FullName,
                Role = dto.Role,
                PasswordHash = HashPassword(dto.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // If user is a student, auto-create a student profile
            if (user.Role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                var student = new Student
                {
                    UserId = user.Id,
                    Department = "Computer Science",
                    GraduationYear = "2025",
                    CGPA = 8.5,
                    Skills = new List<string> { "React", "Python", "Data Structures" }
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }

            var response = GenerateAuthResponse(user);
            return (true, "Registration successful.", response);
        }

        public async Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());
            if (user == null || user.PasswordHash != HashPassword(dto.Password))
            {
                return (false, "Invalid email or password.", null);
            }

            var response = GenerateAuthResponse(user);
            return (true, "Login successful.", response);
        }

        public async Task<(bool Success, string Message, AuthResponseDto? Data)> LoginOrRegisterLinkedInAsync(string email, string fullName)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null)
            {
                user = new User
                {
                    Email = email,
                    FullName = fullName,
                    Role = "Student",
                    PasswordHash = HashPassword(Guid.NewGuid().ToString())
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Auto-create a student profile
                var student = new Student
                {
                    UserId = user.Id,
                    Department = "Computer Science",
                    GraduationYear = "2025",
                    CGPA = 8.5,
                    Skills = new List<string> { "React", "Python", "Data Structures" }
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }

            var response = GenerateAuthResponse(user);
            return (true, "LinkedIn login successful.", response);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private AuthResponseDto GenerateAuthResponse(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyStr = _config["Jwt:Key"] ?? "superSecretPlacementAI360KeySecretKey!";
            var key = Encoding.UTF8.GetBytes(keyStr);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.Name, user.FullName)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _config["Jwt:Issuer"] ?? "placementai.com",
                Audience = _config["Jwt:Audience"] ?? "placementai-client",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);
            _context.SaveChanges();

            return new AuthResponseDto(tokenString, refreshToken, user.Email, user.Role, user.Id);
        }
    }
}
