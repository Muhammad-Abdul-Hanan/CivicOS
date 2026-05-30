using CivicOS.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicOS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("admins")]
        public async Task<IActionResult> GetAdmins()
        {
            var admins = await _userRepository.GetAdminsAsync();
            var result = admins.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString()
            });
            return Ok(result);
        }

        [HttpPost("create-admin")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> CreateAdmin([FromBody] CivicOS.Core.DTOs.Auth.RegisterDto dto)
        {
            var existing = await _userRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest(new { message = "Email already exists." });

            var user = new CivicOS.Core.Entities.User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = CivicOS.Core.Enums.UserRole.Admin
            };

            await _userRepository.CreateAsync(user);
            return Ok(new { message = "Admin created successfully.", user.Id, user.FullName, user.Email });
        }
        [HttpGet("fieldadmins")]
        public async Task<IActionResult> GetFieldAdmins()
        {
            var admins = await _userRepository.GetFieldAdminsAsync();
            var result = admins.Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Role = u.Role.ToString()
            });
            return Ok(result);
        }
    }
}