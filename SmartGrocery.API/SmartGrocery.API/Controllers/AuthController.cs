/*namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;

        public AuthController(SmartGroceryDbContext context) { _context = context; }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            // В реальном проекте тут должен быть BCrypt для проверки хеша пароля!
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == login.Email && u.PasswordHash == login.Password);

            if (user == null) return Unauthorized("Invalid email or password");

            // Возвращаем данные пользователя (в будущем тут будет генерация JWT токена)
            return Ok(new
            {
                user.Id,
                user.Email,
                user.FirstName,
                user.Role // 'customer' или 'admin'
            });
        }
    }
}*/