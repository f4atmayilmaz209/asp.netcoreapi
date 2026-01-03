using ContactlistAPI.Data;
using ContactlistAPI.DTOs.Auth;
using ContactlistAPI.Models.Entities;
using ContactlistAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Permissions;

namespace ContactlistAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TokenService _tokenService;
        private readonly IConfiguration _configs;
        public AuthController(ApplicationDbContext context,TokenService tokenService,IConfiguration configs)
        {
            _context = context;
            _tokenService= tokenService;
            _configs = configs;
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request)
        {
            //check model validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //check if email already exists
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == request.Email);
            //hash password(pin)
            if (emailExists)
            {
                return Conflict("Email already registered.");
            }
            var hashPassword = SecurityService.HashPassword(request.Password);

            //create user entity
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Mobile = request.Mobile,
                Password = hashPassword,
                IsActive = true

            };
            //Save to DB 
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            //return response 
            var response = new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
            };
            return CreatedAtAction(nameof(Register), response);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //find user by email
            var user = await _context.Users
              .FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null || !user.IsActive)
            {
                return Unauthorized("Invalid credentials");
            }

            var isPasswordValid = SecurityService.VerifyPassword(
               request.Password,
               user.Password
            );
            if (!isPasswordValid) return Unauthorized("Invalid credentials");

            var token = _tokenService.GenerateToken(user.Id, user.Email);
            //return response (no jwt yet)

            var response = new AuthResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Token = token,
                TokenExpiry = DateTime.UtcNow.AddMinutes(60)
            };

            return Ok(response);

        }

    }
}
