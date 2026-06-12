using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.DTOs;
using SmartGrocery.API.Models;
using SmartGrocery.API.Services;
using BCrypt.Net;

namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(SmartGroceryDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto register)
        {
            // Проверяем, существует ли пользователь с таким email
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == register.Email);

            if (existingUser != null)
                return BadRequest("User with this email already exists");

            // Хешируем пароль
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(register.Password);

            var newUser = new User
            {
                Email = register.Email,
                PasswordHash = passwordHash,
                FirstName = register.FirstName,
                LastName = register.LastName,
                Phone = register.Phone,
                Role = Models.Enums.UserRole.Customer
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Генерируем JWT токен
            var token = _jwtService.GenerateToken(newUser);

            var userDto = new UserDto
            {
                Id = newUser.Id,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                LastName = newUser.LastName,
                Role = newUser.Role.ToString()
            };

            return Ok(new AuthResponseDto
            {
                Token = token,
                User = userDto
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            // Ищем пользователя по email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            // Проверяем пароль
            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password");

            // Генерируем JWT токен
            var token = _jwtService.GenerateToken(user);

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString()
            };

            return Ok(new AuthResponseDto
            {
                Token = token,
                User = userDto
            });
        }
    }
}