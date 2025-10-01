
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GiftOfGivers.Api.Data;
using GiftOfGivers.Api.Models;

namespace GiftOfGivers.Api.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _pwHasher = new PasswordHasher<User>();

        public AuthService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<User?> RegisterAsync(string firstName, string lastName, string email, string password, int roleId)
        {
            if (await _db.Users.AnyAsync(u => u.Email == email)) return null;

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                RoleID = roleId
            };

            var hash = _pwHasher.HashPassword(user, password);
            user.PasswordHash = System.Text.Encoding.UTF8.GetBytes(hash);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            var hashString = System.Text.Encoding.UTF8.GetString(user.PasswordHash);
            var result = _pwHasher.VerifyHashedPassword(user, hashString, password);
            if (result == PasswordVerificationResult.Failed) return null;

            // create JWT
            var key = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "User")
            };
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(issuer, issuer, claims, expires: DateTime.UtcNow.AddDays(7), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
