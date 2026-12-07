using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartFinance.Application.DTOs;
using SmartFinance.Application.DTOs;
using SmartFinance.Application.Interfaces;
using SmartFinance.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace SmartFinance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UsersController(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var result = new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto )
        {
            var users = new SmartFinance.Domain.Entities.User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _userRepository.AddAsync(users);

            var result = new UserResponseDto
            {
                Id = users.Id,
                FullName = users.FullName,
                Email = users.Email,
                CreatedAt = users.CreatedAt,
                IsActive = users.IsActive
            };

            return CreatedAtAction(nameof(GetUserById),
                new {id=users.Id},result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            user.FullName = dto.FullName;
            user.Email = dto.Email;
            user.IsActive = dto.IsActive;

            await _userRepository.UpdateAsync(user);

            return Ok("User updated successfully.");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult>DeleteUser(int id)
        {
            var userid = await _userRepository.GetByIdAsync(id);

            if(User== null)
            {
                return NotFound("user  not found");
            }

            await _userRepository.DeleteAsync(id);
            return Ok("delete user sucessfully");
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto login)
        {
            var users=await _userRepository.GetAllAsync();

            var user=users.FirstOrDefault(x=>x.Email== login.Email);

            if (user == null)
            {
                return Unauthorized("Invalid Email and Password");
            }
            bool isPasswordIsValid = BCrypt.Net.BCrypt.Verify(
                login.Password,
                user.PasswordHash
                );

            if (!isPasswordIsValid)
            {
                return Unauthorized("Invalid Email and Password");
            }

            // return Ok("Login sucessfully");

            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                message = "Login successful.",
                token = tokenString,
                user = new UserResponseDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    IsActive = user.IsActive
                }
            });
        }
    }
}