using Microsoft.AspNetCore.Mvc;
using EasyAccounting.Application.Contracts;
using EasyAccounting.Application.Dtos;
using EasyAccounting.CrossCutting.Jwt;
using EasyAccounting.CrossCutting.Cryptography;
using EasyAccounting.Domain.Entities;

namespace EasyAccounting.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwt;
        private readonly ICryptographyService _crypto;

        public AuthController(IUserRepository userRepo, IJwtService jwt, ICryptographyService crypto)
        {
            _userRepo = userRepo;
            _jwt = jwt;
            _crypto = crypto;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userRepo.GetByUsernameAsync(dto.Username);
            if (user == null) return Unauthorized("Invalid username or password");

            if (!_crypto.VerifyPassword(user.PasswordHash, dto.Password)) return Unauthorized("Invalid username or password");

            var token = _jwt.GenerateToken(user.UserId.ToString(), user.Username, new[] { user.Role });
            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var existing = await _userRepo.GetByUsernameAsync(dto.Username);
            if (existing != null) return BadRequest("Username already exists");

            var user = new AppUser
            {
                Username = dto.Username,
                PasswordHash = _crypto.HashPassword(dto.Password),
                Role = dto.Role ?? "User",
                IsActive = true
            };

            var id = await _userRepo.CreateAsync(user);
            return CreatedAtAction(null, new { id }, new { id });
        }
    }
}
