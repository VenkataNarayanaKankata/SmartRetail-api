using Microsoft.AspNetCore.Mvc;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly IConfiguration _configuration;

        public AuthController(
            AppDbContext context,
            IConfiguration configuration
        )
        {
            _context = context;

            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.Users.ToList();

            return Ok(users);
        }
        [HttpPost("signup")]
        public IActionResult Signup(SignupDto dto)
        {
            // Check existing user
            var existingUser = _context.Users
                .FirstOrDefault(x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    message = "User already exists"
                });
            }

            var user = new User
            {
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Signup Successful"
            });
        }
        // Login
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            // Find user by email only
            var user = _context.Users
                .FirstOrDefault(x => x.Email == dto.Email);

            // Check user exists and verify password
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password"
                });
            }

            // Claims
            var claims = new[]
            {
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            // Secret Key
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!
                )
            );

            // Signing Credentials
            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            // Create Token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            // Convert Token to String
            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                message = "Login Success",
                token = jwtToken,
                email = user.Email,
                role = user.Role
            });
        }
        [HttpGet("generate-hash")]
        public IActionResult GenerateHash()
        {
            return Ok(BCrypt.Net.BCrypt.HashPassword("Admin@123"));
        }



        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, SignupDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            user.Email = dto.Email;
            user.Password = dto.Password;

            _context.SaveChanges();

            return Ok(new
            {
                message = "User updated successfully"
            });
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(x => x.Id == id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            _context.Users.Remove(user);

            _context.SaveChanges();
        

            return Ok(new
            {
                message = "User deleted successfully"
            });
        }

    }
}